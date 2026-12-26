# Audit against the game's code

Version 0.12.0 of Downstream, checked against Rain World 1.11.8, SlugBase 2.9.3 and the installed Dev Console. Written 24 December 2026.

**How it was done:** by reading our code beside the decompiled source, and by decoding the room files installed on this PC. Nothing was run in the game, and no code was changed. **All seven findings were fixed later the same day,** and say so. Findings 1 and 2 were checked in the real game, and 3 to 7 have only been built and checked against the source. **On 26 December 2026 the smaller mistakes in the tables were fixed too,** apart from four that say why not. The Heir's glow now takes the colour of whoever is glowing, which matters in co-op only. The tests outside the game cover the history ones. Nobody has watched a rimecoat stay out past the end of a cycle yet. The line numbers for the files they touched are from before that. "Correct" means the source agrees with us, not that it was seen working.

**Verdicts**

- **Correct:** the game does what our code assumes.
- **Wrong:** it doesn't. Each one says how much that matters.
- **Unsure:** reading wasn't enough to tell, and it says what would.

Game files are named as `File.cs:line` in the decompiled folder. Ours start with `src/` or `tools/`.

## Worst findings first

### 1. Opening the sluice can trap the player in a pipe

**Fixed.** `src/Sluice/WaterPaths.cs` swaps in pathfinding data made for the level the room has now, both as a room loads and when a region is put together. With none that fits, the room still loads, but creatures have no routes in it. The deep gate now loads shut and then opens, for the same reason. Checked in the real game with `tools/playtest`: 432 room loads, covering every room in each era with the sluice shut and open, and all of them fit. The same check on the old version found 144 wrong of 144, and reading past the end in four flooded rooms: the three below and `DGUT_A02`.

**What was wrong, serious.** `src/Sluice/SluiceWater.cs:52-63`

- **We assume** that changing the water level on a room's second line is enough, because the game works out everything else from it.
- **What the game does:** each room file also stores pathfinding data, made with the level written in the file. When that data is made, the room has no game attached (`RoomPreprocessor.cs:11`), so our hook skips it. In a room that is dry in its file, creatures that live only in water get a stored list one entry long. If the room then loads flooded, the game expects one entry per tile and reads past the end (`CreatureSpecificAImap.cs:224`). Only a different kind of error is caught (`RoomPreprocessor.cs:110`), so the loading thread stops.
- **What happens:** `Room.ReadyForAI` never runs. The room has no creatures, and its rusted poles and hard resin never become climbable. If a creature that needs pathfinding is already out in the room, the room is never ready for the player either (`Room.cs:531`, `ShortcutHandler.cs:323`), and he waits in the pipe forever.
- **Where:** `DGUT_A01`, `DGUT_A03` and `DSLU_A01`, whenever the sluice is open, for both slugcats. The one-entry lists are there in the installed files, for leeches and leviathans.
- **To see it:** run `downstream_sluice open`, go a few rooms away, then enter `DGUT_A01`.
- **Related, small for now:** in the other rooms whose level changes, the stored data for water creatures is for the wrong level. It starts to matter once finding 2 is fixed, so fix the two together.

### 2. No room we ship has real pathfinding data

**Fixed.** `tools/bake_rooms.py` has the game make it, and the rooms now ship with it. 3,967 of 10,380 links between different entrances work, where none did. `RoomBuilder` keeps it when a room's walls and water haven't changed, and the `routes` test fails for a room without it.

**What was wrong, in every region.** All room files in `mod/world`

- **We assume** (by shipping rooms with that line empty) that the game fills it in.
- **What the game does:** it wants data of generation 20 (`World.cs:346`). Anything older is redone on every region load and written back to the file (`WorldLoader.cs:1892-1913`). The full version is only made when the game's `bake` setting is on, and it is off by default (`RainWorld.cs:1786`). Otherwise the game maps only the entrances and stops (`AIdataPreprocessor.cs:115`, `:191`).
- **Measured:** in our installed rooms, 0 of 12,555 links between entrances can be used by any creature. In the game's own `SU_A20` it is 296 of 1,500, and in `SU_A23` it is 60 of 240. Every older-generation file (17 or 19) in the game's own world folder is for a room its region doesn't use.
- **What happens:**
  - Creatures that aren't on screen can't cross a room, so they don't migrate, scavengers don't travel in squads, and nothing far away finds its way home (`AbstractCreatureAI.cs:621`, `AbstractSpacePathFinder.cs:82-176`).
  - Creatures on screen get no distances to exits and dens for most tiles. Bats, lantern mice and threat tracking use these.
  - Every region load does this work again.
- **Never processed at all:** `dmid_a06east`, `dmid_b01east` and `su_walltest`.
- **Way out:** ship files made once with `bake` on.

This probably makes our regions feel emptier and easier than they were designed to be. Judge creature numbers again after fixing it.

### 3. Without Downpour, the Heir's ending stops on an empty screen

**Fixed.** The ending asks for statistics only when Downpour is on, as the game's own endings do. Without it, the credits lead to the main menu. Built, but not yet seen in the game.

**What was wrong, serious for those players.** `src/Gate/Ending.cs:55-58`

- **We assume** that asking for statistics after the credits works for anyone.
- **What the game does:** the game hands the campaign's data to the credits only when Downpour is on (`RainWorldGame.cs:2547`). Without it the credits have nothing to pass on (`EndCredits.cs:286`). The statistics screen builds its picture, numbers and buttons only when it receives that data (`KarmaLadderScreen.cs:323`), so it opens with no way out. The Watcher alone doesn't help.
- **What is safe:** the ending itself is saved before the credits, so closing the game loses nothing.
- **On this PC** Downpour is switched on, so you wouldn't see it. The mod doesn't require Downpour.
- **To see it:** turn Downpour off and finish the Heir's campaign.

### 4. The Heir's history and key can change

**Fixed.** `Era` keeps a new campaign's number through every death before the first sleep, so the key stays the same. Only a campaign that has never been saved can inherit. Quitting before the first sleep still starts over with a new key, because the campaign menu then offers only a new game. Built, but not yet seen in the game.

**What was wrong.** `src/Eras/Era.cs:32`, `src/History/HistoryStore.cs:56-68`, `src/Gate/KeyPattern.cs:19`

- **Before his first sleep:** we say the inherited copy is kept from the first cycle. The game writes that section only into a save that already exists (`PlayerProgression.cs:3011`), and a new campaign has none until its first sleep. Each death or quit before then starts a fresh save. He inherits again, and the number that makes a key for an Heir without a history is rolled again (`SaveState.cs:271`). The Forebear's own key changes the same way before his first sleep.
- **Mid-campaign:** loading runs every cycle, so an Heir who began with no history takes on the next one locked, even far into his campaign. His world can switch from west to east. `HANDOFF.md` already lists this.

### 5. Emptied lizard dens overwrite the newcomers

**Fixed.** `LizardDens` now runs before `Newcomers`, so rimecoats and prowlers are added after the swap. Strawberry lizards still don't move into a den the Forebear emptied, on purpose: no lizards return to those. Built, but not yet seen in the game.

**What was wrong.** `src/History/LizardDens.cs:81-104` with `src/Futures/Newcomers.cs:22-41`

- **We assume** that the three hooks on `WorldLoader.GeneratePopulation` work in any order.
- **What happens:** `Newcomers` is added last, so it runs first. `LizardDens` then sees the lizards it just added and, in any room the Forebear wiped out, turns them into a centipede and egg bugs.
- **Who is lost:** rimecoats (`DMID_B01`), strawberry lizards (`DMID_A02`, `DWWL_A01`), and the prowlers that came through broken gates (`DMID_A06`, `DWWL_A01`, `DSLU_A01`, `DGUT_A09`).

### 6. The Heir's map shows the Forebear's gate costs

**Fixed.** The map now asks `HeirGates` and `FailedGates` too, and marks a broken gate as open. The Heir's gates also follow Remix's option to switch off gate karma, which they used to undo. The fast travel map has no running game to ask, so it may still show a price on broken gates. Built, but not yet seen in the game.

**What was wrong.** `src/Gate/HeirGates.cs:20-31`, `src/Futures/FailedGates.cs:44-56`

- **We assume** that changing a gate's requirements in the gate room is enough.
- **What the game does:** the map reads the numbers straight from the locks file (`HUD/Map.cs:1300-1328`). It shows the wrong price at four gates, and a price on broken gates that are free.

### 7. The rimecoat has no voice

**Fixed.** It is given a pink lizard's voice. It is still silent under the snow. Built, but not yet seen in the game.

**What was wrong.** `src/Creatures/Rimecoat.cs:49-80`

- **We assume** a pink lizard's build brings its voice. `src/Creatures/RimecoatAmbush.cs:331` goes on to silence it only while it is under the snow.
- **What the game does:** it picks a lizard's voice by the breed's own type (`LizardVoice.cs:268`). A type it doesn't know gets no sound, so it never hisses, even in a chase. That makes it harder to notice than intended.

## Save data

| Where | What we assume | What the game does | Verdict |
|---|---|---|---|
| `src/Eras/Era.cs:18` `SaveState.LoadGame` | It runs for new and existing saves | It does, for both (`PlayerProgression.cs:2965`, `:2974`, `:3000`) | **Correct** |
| `src/Eras/Era.cs:28`, `:34` timeline | Setting it here picks the version of the world | True in play (`RainWorldGame.cs:537`, `OverWorld.cs:65`). Menus and maps outside a save always treat the Heir as the west one (`HUD/Map.cs:2435`, `FastTravelScreen.cs:318`), but none of our files there differ | **Correct** in play. **Wrong** in menus, no effect today. Left as it is, because none of our files there differ |
| `src/Eras/Era.cs:32` | He takes his history once | Again on every load until he has one | **Wrong**, finding 4, now fixed |
| `src/Eras/Era.cs:35`, `src/Towers/TowerRooms.cs:17` | A new Heir starts in the west tower's room, so only that needs changing | Yes, from `heir.json`. Later shelters are left alone | **Correct** |
| `src/History/HistoryStore.cs:19` recording | Kept with the world, so dying or quitting undoes it | Yes | **Correct** |
| `src/History/HistoryStore.cs:29` locked | Shared by the slot, and kept when a campaign is deleted | Yes, and nothing leaks between slots | **Correct** |
| `src/History/HistoryStore.cs:35`, `:60` inherited | Kept from his first cycle, because it goes with what survives death | Only after his first sleep | **Wrong**, finding 4, now fixed |
| `src/History/HistoryStore.cs:14` key names | SlugBase matches keys by how they start | It does, and none of ours starts with another | **Correct** |
| `src/History/HistoryStore.cs:22`, `src/History/PlacedRopes.cs:50`, `src/History/Stashes.cs:29` | No data found means there was none | SlugBase also returns nothing if the text can't be read, and has already removed it. We then save an empty record over it | **Wrong**, rare. Left as it is: an empty record is the only safe thing to go on with |
| `src/History/HistoryStore.cs:45` | Shelters need recording here, because otherwise that waits for sleep or a gate | Yes | **Correct** |
| `src/History/HistoryStore.cs:52` | Lighting the lamp locks everything done so far | Yes, including deeds from this cycle that a later death undoes for the Forebear | **Correct**, already an open question |
| `src/History/SlotProgress.cs:25` `SaveProgression` | Returns false if the game refuses | False when the mod list changed (`PlayerProgression.cs:2520`), true if it only waits. The Heir still looks unlocked until a restart | **Correct** |
| Same line, `saveMaps: false` | Leaves maps alone | Also forgets shelters first found this cycle (`PlayerProgression.cs:2587-2591`). The game's own partial saves do too | **Wrong**, small, now fixed |
| `src/History/SpearRecorder.cs:8`, `:17-31` `Spear.ChangeMode` | A thrown spear sticking in a wall ends in this mode | Yes. Whether it lies flat comes from the sign of its cycle count, as we read it (`Spear.cs:337-360`) | **Correct** |
| `src/History/SpearRecorder.cs:26` comment | `setRotation` is set only when a pole forms | It is also set on throwing (`Weapon.cs:498`, `:676`). The other checks cover it | **Wrong** comment, no effect, now fixed |
| `src/History/SpearRecorder.cs:9`, `:33-42` `resetHorizontalBeamState` | Called only when something pulls a spear out | Yes: the player (`Spear.cs:722`) or a lizard's tongue (`LizardTongue.cs:354`) | **Correct** |
| Same record, over time | A record means the spear is still there | Spears drop out by themselves after 3 to 6 cycles (`RegionState.cs:756`) without that call. One spear thrown again can leave several poles | **Unsure** whether you want that |
| `src/Eras/RustedPole.cs:34`, `:54`, `:69-82` | Tiles can be made climbable once pathfinding is ready | Yes. In the rooms of finding 1 that moment never comes | **Correct** |
| `src/History/Stashes.cs:42` `AdaptRegionStateToWorld` | Runs on sleeping and on leaving by gate | Yes (`OverWorld.cs:598-608`) | **Correct** |
| `src/History/Stashes.cs:77` | Spears in walls are recorded elsewhere | Not one a scavenger stuck there, which is in neither record | **Wrong**, tiny, now fixed |
| `src/History/Stashes.cs:43`, `:82-110` `Room.Loaded` | Things added after the room loads become real, and a line that can't be read gives nothing | Yes (`SaveState.cs:1709`) | **Correct** |
| `src/History/Stashes.cs:47-56` | This lists everything that lasts | Cling resin isn't in it | **Unsure** whether on purpose |
| `src/History/LizardDens.cs:30-47` `AddKill` | Repeat kills are ignored, and an ID leads back to its den | Yes (`PlayerSessionRecord.cs:76-92`). A lizard that respawned counts again, which fits the outline's rule | **Correct** |
| `src/History/ScavengerStanding.cs:28-39` | Opinions are stored by community, then region, with "everywhere" first | Yes | **Correct** |
| `src/History/ScavengerStanding.cs:20`, `:37` | Opinions under 0.02 can be dropped | The Heir then gets the game's starting value, and `Settlement` acts as if they never met in the Middens | **Wrong**, small, now fixed |
| `src/History/ScavengerStanding.cs:24`, `:46` `StoryGameSession.ctor` | Reputation is empty until he first sleeps | Yes (`StoryGameSession.cs:145`) | **Correct** |
| `src/History/HeirUnlock.cs:12` `SlugcatUnlocked` | Every lock check comes through here | Yes. The menu's own check first lets in anyone who already has a save (`SlugcatSelectMenu.cs:1947`), so an Heir already begun stays playable | **Correct** |
| `src/History/HeirUnlock.cs:13` menu | Pages exist once the menu is built | Yes | **Correct** |
| `src/Gate/KeyPattern.cs:39-43` | The save's number never changes | It is saved with the first sleep, and rolled again before that | **Wrong**, finding 4, now fixed |
| `src/Slugcats.cs` names | They can be compared before SlugBase registers them | Yes, they compare by name | **Correct** |

## Creature spawns

| Where | What we assume | What the game does | Verdict |
|---|---|---|---|
| `src/History/LizardDens.cs:31`, `src/Sluice/WaterCreatures.cs:9`, `src/Futures/Newcomers.cs:19` `GeneratePopulation` | The list can be edited before the game uses it | Yes | **Correct** |
| All three, changing the same list each load | Counting of who respawns still works | Yes, as long as the history stays the same. New dens go at the end, and `world.spawners` has to be replaced, as we do (`WorldLoader.cs:1515`, `:1549`) | **Correct** |
| `src/History/LizardDens.cs:81-104` | Only the original lizards are in the list | Newcomers are already there | **Wrong**, finding 5, now fixed |
| `src/History/LizardDens.cs:57`, `:87` lineages | A lineage has a current type at this point | Not on the first load (`WorldLoader.cs:1569`), so it isn't replaced. Our regions have none, but the game's own do | **Wrong**, only outside our regions, now fixed |
| `src/History/LizardDens.cs:100` | The first single centipede in the room is ours | It could be one that already lived there, so the egg bugs may share its den | **Wrong**, harmless, now fixed |
| `src/Sluice/WaterCreatures.cs:28-32` | Setting a den to 0 empties it without moving others | Yes. In a wiped-out room `LizardDens` then fills an emptied salamander den | **Correct** |
| `src/Sluice/WaterCreatures.cs:39-44`, `src/Sluice/WaterLevels.cs:28-37` | The marker can be found in the plain settings file | True today. It must sit at 0,0, and a settings file for one timeline would be missed | **Correct**, fragile |
| `src/Futures/Newcomers.cs:51-57` strawberry lizards | They need shared Downpour or Watcher content | Yes | **Correct** |
| `src/Futures/Newcomers.cs:66-74` | A den's number is its place in the room's node list | Yes | **Correct** |
| `src/Futures/Settlement.cs:58` with `Newcomers.cs:43` | Changing the number of scavengers is safe | Yes. Under finding 2 those who aren't on screen can't travel | **Correct** |

## Gates

| Where | What we assume | What the game does | Verdict |
|---|---|---|---|
| `src/Gate/HeirGates.cs:20` | Called after the file is read and before symbols are drawn | Yes (`RegionGate.cs:202`) | **Correct** |
| `src/Gate/HeirGates.cs:29-30` | Nothing else has set these | Remix's option to switch off gate karma is set there (`RegionGate.cs:699`), and we undo it for the Heir | **Wrong**, only with that option, now fixed |
| The same gates on the map | The map follows the gate | It reads the file | **Wrong**, finding 6, now fixed |
| `src/Futures/FailedGates.cs:29`, `:51` `RegionGate.ctor` | An unlocked gate lets anyone through | Yes | **Correct** |
| The same, symbol colour | Not considered | The symbol turns blue like any unlocked gate, because its colour is chosen later (`GateKarmaGlyph.cs:84`, `:391`) | **Correct** |
| `src/Futures/FailedGates.cs:53-54` | Full water or battery keeps it working | Yes, both only need to be above half | **Correct** |
| `src/Futures/FailedGates.cs:88` | Doors are at the same three places in every gate | Yes | **Correct** |
| `src/Gate/DeepGate.cs:20`, `:42` | One set of attempts per cycle | Yes, each cycle is a new game object | **Correct** |
| `src/Gate/DeepGate.cs:57-61` | Changing tiles makes a solid door, and those tiles are open in the file | Yes, both. Creatures' paths don't change with it, so a room must load with it shut to fit its stored paths. Fixed with finding 1 | **Correct** |
| `src/Gate/DeepGate.cs:142-148` | We can add water and raise it ourselves | Yes, because that room has no rain danger to pull it back (`RoomRain.cs:355-375`) | **Correct** |
| `src/Gate/GateTypes.cs:31`, `:38` | Rectangle data can be made for a new type | Yes | **Correct** |
| `src/Gate/GateTypes.cs:32`, `:41-56` | Settings are ready when the room has loaded | Yes | **Correct** |
| `src/Gate/KeyPattern.cs:17` | The symbols are `smallKarma0` to `4`, and `9-9` | Yes (`HUD/KarmaMeter.cs:151-153`) | **Correct** |
| `src/Gate/Ending.cs:56` `BeatGameMode` | Marks him ascended and saves | Yes | **Correct** |
| `src/Gate/Ending.cs:57-58` | Credits lead on to statistics | Only with Downpour | **Wrong**, finding 3, now fixed |

## Sluice

| Where | What we assume | What the game does | Verdict |
|---|---|---|---|
| `src/Sluice/SluiceWater.cs:26` `LoadFromDataString` | Settings are ready before this | Yes (`Room.cs:642`, `RoomPreparer.cs:53`) | **Correct** |
| `src/Sluice/SluiceWater.cs:25`, `:46-50` `GenerateEmptyData` | A new type starts with no data, so we can give it ours | Yes, and the levels are then read from the settings file | **Correct** |
| `src/Sluice/SluiceWater.cs:52-63` | Changing one line is enough | Not for stored pathfinding | **Wrong**, finding 1, now fixed |
| `src/Sluice/WaterLevels.cs:13-25` | The second line is size, water row, and whether water is in front | Yes | **Correct** |
| `src/Sluice/GreatSluice.cs:57`, `:58`, `:81-85` | As for the deep gate's data and door | Yes, and those tiles are open in the file | **Correct** |
| `src/Sluice/GreatSluice.cs:137-142` | A row's water height is the row times 20, plus 10 | Yes. Nothing else moves it in that room | **Correct** |
| `src/Sluice/GreatSluice.cs:128`, `src/Towers/Beacon.cs:117-120` `AddMessage` | Text, wait, time, darken, hide the HUD | Yes (`HUD/TextPrompt.cs:512`) | **Correct** |

## The Heir's time

| Where | What we assume | What the game does | Verdict |
|---|---|---|---|
| `src/Futures/Future.cs:13` | The timeline tells the two futures apart | Yes, in play | **Correct** |
| `src/Futures/ColdWeather.cs:36`, `:52-56` `GenerateEmptyData` | As for the sluice's levels | Yes | **Correct** |
| `src/Futures/ColdWeather.cs:37`, `:59-90` `Room.Loaded` | Objects added before the game loads the room are used, and aren't saved | Yes. Settings are read fresh each time | **Correct** |
| `src/Futures/ColdWeather.cs:75-77` | Blizzard danger gives cold in any room, and rain strength sets the wind | Yes (`Room.cs:842`, `RoomCamera.cs:706-718`). These rooms then have no deadly rain, so at the end of a cycle only the cold can kill | **Correct** |
| `src/Futures/ColdWeather.cs:80-88` | One patch of snow per screen is enough | Yes. The game draws up to 20 that are in view (`RoomCamera.cs:3040-3064`) | **Correct** |
| `src/Futures/ColdWeather.cs:38`, `:94-98` `HypothermiaUpdate` | `HypothermiaGain` is what this step added, and creatures aren't protected here | Yes (`Creature.cs:1373-1478`, `AbstractCreature.cs:1173-1177`). Warmth isn't scaled down with it, so lanterns help him more than they help Saint | **Correct** |
| `src/Futures/ColdWeather.cs:39`, `:100-104` `FollowConnection` | Its number is the running speed | Yes | **Correct** |
| `src/Futures/ColdWeather.cs:40`, `:106-110` `GetDesiredCycleLength` | Called once per cycle | Yes, and gates don't scale it twice | **Correct** |
| `src/Futures/Settlement.cs:40`, `:41`, `:84-104` | A lantern on a stick can be added the same way, and warms him | Yes to both | **Correct** |

## The rimecoat

| Where | What we assume | What the game does | Verdict |
|---|---|---|---|
| `src/Creatures/Rimecoat.cs:23`, `:40` `InitCustomTemplates` | Empty, and called after the game's own creatures are made | Yes, and before anything is numbered (`StaticWorld.cs:2370`, `:3613`) | **Correct** |
| `src/Creatures/Rimecoat.cs:51` | Copying the pink lizard's parent makes it a lizard | Yes (`CreatureTemplate.cs:408`) | **Correct** |
| `src/Creatures/Rimecoat.cs:55-56` | It can use the pink lizard's stored paths | Yes, some of the game's own breeds do this too. Today those paths are empty, as in finding 2 | **Correct** |
| `src/Creatures/Rimecoat.cs:57` `BlizzardAdapted` | It doesn't mind the cold | It gives immunity only in Saint's world (`AbstractCreature.cs:1173`). `ColdWeather.cs:97` protects it instead | **Wrong**, no effect. Left as it is |
| `src/Creatures/Rimecoat.cs:58` `BlizzardWanderer` | It stays out past the end of the cycle | Also only in Saint's world (`AbstractCreature.cs:1179`), so it goes home when rain is due | **Wrong**, small, now fixed |
| `src/Creatures/Rimecoat.cs:49-80` voice | It sounds like a pink lizard | It is silent | **Wrong**, finding 7, now fixed |
| `src/Creatures/Rimecoat.cs:24`, `:83-92` `InitStaticWorld` | Relationships are finished by then, and can be copied from pink | Yes, including Downpour's and The Watcher's | **Correct** |
| `src/Creatures/Rimecoat.cs:25` `ApplyPalette` | A lizard's body is drawn in the palette's black | Yes | **Correct** |
| `src/Creatures/Rimecoat.cs:26-27` | The two icon lookups can be answered for a new type | Yes, and the icon exists | **Correct** |
| `src/Creatures/RimecoatAmbush.cs:43`, `:59-66` `LizardAI.ctor` | The game gives lurking only to certain breeds, and it can be added after | Yes, four breeds, in the same way (`LizardAI.cs:652-657`) | **Correct** |
| `src/Creatures/RimecoatAmbush.cs:44`, `:69-76` `LizardAI.Update` | The game lets it stop a few tiles short | Yes, up to 5 (`LizardAI.cs:1022`) | **Correct** |
| `src/Creatures/RimecoatAmbush.cs:45-47` `LurkTracker` | Bad spots score far below -5000, and the spot sometimes jumps anywhere | Yes to both | **Correct** |
| `src/Creatures/RimecoatAmbush.cs:48`, `:142` `Lizard.Update` | Our choice of target holds, because it is made after the game's | Yes | **Correct** |
| `src/Creatures/RimecoatAmbush.cs:49`, `:305` `FollowConnection` | Skipping it keeps it still | Yes | **Correct** |
| `src/Creatures/RimecoatAmbush.cs:50`, `:310-323` `EnterAnimation` | The lunge's direction is set here and can be replaced after | Yes, with the same sum as the game's (`Lizard.cs:626-643`) | **Correct** |
| `src/Creatures/RimecoatAmbush.cs:51`, `:325` `Violence` | Any hit arrives here | Yes | **Correct** |
| `src/Creatures/RimecoatAmbush.cs:52`, `:331` `MakeSound` | The version with a strength catches both | Yes, the other calls it (`LizardVoice.cs:246-251`) | **Correct** |
| `src/Creatures/RimecoatAmbush.cs:53`, `:341-360` `DrawSprites` | Some parts are only shown or hidden when they change | Yes, so putting them back first is right | **Correct** |
| `src/Creatures/RimecoatAmbush.cs:54` **reflection**, `VisibilityBonus` | Lizards have their own version of this, and -1 is the lowest | Yes (`Lizard.cs:322`, `BodyChunk.cs:164`) | **Correct** |
| `src/Creatures/SnowMound.cs:7`, `:123`, `:169` | These pictures and this shader exist | Yes | **Correct** |

## Towers, gear and the Heir

| Where | What we assume | What the game does | Verdict |
|---|---|---|---|
| `src/Towers/Beacon.cs:42`, `:45-51` `Room.Loaded` | As for the gates | Yes | **Correct** |
| `src/Towers/Beacon.cs:73-81`, `src/Gate/Ending.cs:37-43` `LightSource` | With `requireUpKeep`, it lasts only while told to stay | Yes (`LightSource.cs:249`) | **Correct** |
| `src/Gear/GearHooks.cs:12`, `:22-29` `Realize` | Types the game doesn't know are left empty | Yes | **Correct** |
| `src/Gear/GearHooks.cs:13`, `:31` `Grabability` | They can't be picked up unless we say so | Yes (`Player.cs:11188`) | **Correct** |
| `src/Gear/GearHooks.cs:14`, `:34-46` `ThrowObject` | It can be replaced for one item | Yes. It skips the small tiredness and the glance that a normal throw gives | **Correct** |
| `src/Gear/GearHooks.cs:15`, `:51` | As for the other rectangle types | Yes | **Correct** |
| `src/Gear/GearHooks.cs:16`, `:57` `firstTimeRealized` | Cleared while loading, so it must be read first | Yes (`Room.cs:2457`). It is new each time a region loads, so gear comes back each cycle and after a gate | **Correct** |
| `src/Gear/GearHooks.cs:17`, `:80-85` icons | Those icons exist | Yes | **Correct** |
| `src/Gear/ClingResin.cs:35-42`, `src/Gear/SailSeed.cs:38-45` `unrecognizedAttributes` | Extra values are saved and come back | Yes, for plain items like these (`SaveState.cs:1909-1913`) | **Correct** |
| `src/Gear/TetherSpool.cs:101` `TerrainImpact` | The direction points at the surface it hit | Yes | **Correct** |
| `src/Gear/ResinGrip.cs:30` `MovementUpdate` | The jump can be taken before the game sees it | Yes (`Player.cs:12108`) | **Correct** |
| `src/Gear/ResinGrip.cs:107-108`, `:119-120` | A player's `gravity` doesn't include the room's | It does (`PhysicalObject.cs:230`), so the room's is counted twice | **Wrong**, only where gravity isn't normal, now fixed |
| `src/Gear/ResinMark.cs:30`, `:73` | As for the rusted poles | Yes, with the same exception | **Correct** |
| `src/Gear/HangingRope.cs:11`, `:44-49`, `:102-117` climbable vines | Any object of this kind can be climbed | Yes (`Player.cs:12366-12430`). There is no grabbing or climbing sound, because the game plays those only for its own vines | **Correct** |
| `src/Gear/RopeStore.cs`, `src/Gear/Glide.cs`, `src/Gear/Updraft.cs` | They only use tiles, speeds and positions | Yes | **Correct** |
| `src/Heir/HeirSpeed.cs:19`, `:35-55` | Speeds are read from the stats, and starving makes new ones | Yes (`Player.cs:4305`, `:4665`) | **Correct** |
| The same, in co-op | Each Heir has stats of his own | Not followed through for Jolly Co-op and slugpups | **Unsure**, needs a co-op test |
| `src/Heir/HeirFur.cs:26-30` | Every body colour goes through `SlugcatColor` | Yes. His glow and the HUD ask separately and get his hungry colour (`PlayerGraphics.cs:1905`) | **Correct**, with that gap |
| `src/CampaignMenu/StandInArt.cs:14`, `:25-28` | These are Survivor's own numbers | Yes | **Correct** |

## Startup, debug commands and tools

| Where | What we assume | What the game does | Verdict |
|---|---|---|---|
| `src/Plugin.cs:43`, `:51` `OnModsInit` | It can run again, so hook only once | Yes | **Correct** |
| `src/Plugin.cs:79` | Dev Console can be found by its ID, and its code is left alone without it | Yes | **Correct** |
| `src/Debug/DebugCommands.cs:19-61` | Dev Console's builder takes help, options and a handler, once each | Yes | **Correct** |
| `src/Debug/DebugCommands.cs:120-122` | An item can be added and made real in one go | Yes | **Correct** |
| `src/Debug/DebugCommands.cs:164` | He goes numb at 0.80 | Yes (`Creature.cs:1443`) | **Correct** |
| `src/Debug/TestWall.cs:14`, `:19-24` `ExitIndex` | With no matching pipe the game gets -1 and fails | Yes (`AbstractRoom.cs:475`) | **Correct** |
| `src/Debug/TestWall.cs:35-53` | These are the steps for entering a pipe | Yes (`Creature.cs:1022-1063`), without the sound and Remix's door rule | **Correct** |
| `tools/map/exporter/MapExporter.cs:58-65` | Nothing it does can touch your saves | True with Downpour on, because safari mode never saves. With it off, a "quit" is written straight to the save (`PlayerProgression.cs:3077`), which these blocks miss | **Wrong** without Downpour. Not fixed: the map tool is being worked on separately |
| `tools/map/exporter/MapExporter.cs:53`, `:56`, `tools/playtest/PlayTest.cs:35`, `:40` `RainWorld.Start` | It runs before any save is loaded, so the other hooks can wait until then | Yes | **Correct** |
| `tools/map/exporter/MapExporter.cs:67` `SerializeValue` | The game's JSON writer can be handed our own types | Yes, once they are turned into plain lists first, as here | **Correct** |
| `tools/map/exporter/MapExporter.cs:73-74` **reflection** | `RainWorldGame` has its own `TimeSpeedFac`, `InitialBlackSeconds` and `FadeInTime` | Yes (`RainWorldGame.cs:345`, `:549`, `:573`) | **Correct** |
| `tools/map/exporter/MapExporter.cs:75` `WorldLoaded` | The original can't run without a gate | It now also handles warps. I didn't follow what it does with neither | **Unsure**, harmless since it is skipped |
| `tools/map/exporter/MapExporter.cs:68-79`, `:126-148`, `:203-254` and `RegionInfo.cs` | Time, input, loading and camera can be driven this way | Yes | **Correct** |
| `tools/playtest/PlayTest.cs:42-48` | Never saves anything | The same path is open here, when he dies or the game quits. `run.py` compares the save folder before and after, so it would be noticed | **Wrong**, low risk, now fixed |
| `tools/playtest/PlayTest.cs:49-76` | A new campaign, room and keys can be put in this way | Yes | **Correct** |
| `tools/playtest/PlayTest.cs:91-100`, `:134`, `:180`, `:219-221`, `:293-309` **reflection** on our own code | These names exist in our code | Yes, all of them | **Correct** |
| `tools/tests/game_members.ps1` | Finds anything we use that the game doesn't have | Yes, but only names. It couldn't have caught any finding here | **Correct** |

## Comments and notes that are wrong

These would mislead the next person:

- `src/Sluice/SluiceWater.cs:52`: "changing it here is enough". Finding 1, now corrected.
- `src/History/HistoryStore.cs:56-59`: "kept from his first cycle instead of his first hibernation". Finding 4.
- `src/Gate/KeyPattern.cs:19`: "dying can't change what a Forebear has already seen". Not before his first sleep. `OUTLINE.md` says the same.
- `src/History/SpearRecorder.cs:26`: "sets setRotation only when the spear forms a pole". It does so on throwing too.
- `tools/playtest/PlayTest.cs` and `tools/map/exporter/MapExporter.cs:58`: neither blocks every way of saving.

## Suggested order for fixing

1. **Findings 1 and 2 together.** Done.
2. **Finding 3.** Go to the main menu after the credits when Downpour is off.
3. **Findings 4 and 5,** before anyone starts a long campaign.
4. **Findings 6 and 7,** then the small ones.
5. **Playtest after 1 and 2,** because creatures will move about far more than they do now.
