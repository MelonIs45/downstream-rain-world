# Handoff

Last updated on December 26, 2026, for a fresh session. It covers where things stand and what isn't obvious from the code or the outline, plus how to set up another PC.

- [Game plan](Downstream%20a%20Rain%20World%20successor%20game%20plan.md): the original design
- [OUTLINE.md](OUTLINE.md): the living plan, with milestones, region sizes, gate karma, and what is built and tested
- [docs/region-map.svg](docs/region-map.svg): the draft map of every region

A new Claude session won't remember earlier conversations. Have it read this file and `OUTLINE.md` first. `CLAUDE.md` holds the short rules it loads by itself.

## Where things stand

- **Version 0.12.0 is built, installed and pushed, and the whole playtest checklist passed on December 24, 2026, apart from the error log.** On December 23 and 24 some of its rooms were looked at in the Middens, the Rootdeep and the East Wall, which led to the room changes below. Session 1, on history, was played on this PC. Sessions 2 to 6 were played on another one. Sessions 2 and 3, the west Forebear and west Heir, were most likely on `a6a1ab7`, which was GitHub's latest then and has none of the audit fixes, creature routes or new room shapes. Sessions 4 to 6 came after `ea148c7` was pushed, which has them all, but nobody confirmed that PC was updated. Check 23, the error log, was skipped for session 2 and has no result for the others. 0.5.1 was played on December 23, 2026, and 0.5.2 answered what came out of that. In 0.5.0 the Forebear reached the tower, and the lamp saved his history with no errors.
- **Playable:** 50 Gutterlands rooms, 50 in the Middens, 20 in the Rootdeep, 40 in the Sluiceworks, thirteen karma gates, 22 West Wall rooms, 21 East Wall rooms, 25 in the Cable Canopy between them, and 9 rooms in each of the Twin Spires on top. The Forebear climbs either one, and the Heir starts at the top of the same one. He can go all the way down to an ending.
- **0.5.1 changed** the Gutterlands from 5 rooms in a line to 17 in loops, gave them a Garbage Wastes look, and added real light and shadow to every room.
- **0.5.2 changed** the shape of all 14 ordinary Gutterlands rooms, gave parts of the region their own look, turned three shelters round to face the way in, and fixed the in-game map, which drew open space as if it were poles.
- **0.6.0 added** the first part of the Middens, with a gate on each side, a toll and a merchant. Colours now change bit by bit, from the brown of Garbage Wastes at the start to the dusty colours of the wall.
- **0.7.0 added** the start of milestone 7: the key, the deep gate, the Heir's own gate costs, a simple ending and the first part of the Rootdeep.
- **0.8.0 added** the start of milestone 8: the great sluice, which changes the water in the low rooms for both slugcats, and the first part of the Sluiceworks.
- **0.9.0 added** the start of milestone 9: a second tower to choose, and the first part of the East Wall.
- **0.10.0 added** the start of milestone 10: cold or violent rain for the Heir depending on the tower, two broken gates, two Middens rooms under the fallen wall, and a scavenger town or ruin. It also fixed rain, which couldn't kill anyone in the open.
- **0.10.1 turned** the Middens and the West Wall round, so that they really are west of the start, as on the region map. The Gutterlands gatehouse moved to the west end, and a junction and a shelter were added.
- **0.11.0 added** the start of milestone 11: cling resin for bare walls, which leaves handholds for the Heir, and the rimecoat, a lizard that hides under the snow. A script has tried both in the real game.
- **0.12.0 added** the start of milestone 12: background sounds for each kind of place and future, and danger music, which was silent before.

- **Since 0.12.0, with the version number unchanged:** creatures have real routes through every room, at every water level. Before this they had none, so nothing travelled between rooms out of sight, and flooding a dry room could stop it from ever loading. **Expect more creatures on the move, and judge the difficulty again.** This was findings 1 and 2 of `AUDIT.md`. Findings 3 to 7 are fixed and installed as well, but **nobody has checked them by name in the game**: the ending without Downpour, a key and history that stay put, newcomers in emptied dens, gate costs on the Heir's map, and the rimecoat's voice.

### What was being worked on

**Changes from the user's own playing, December 25. Drawn and tested by script in the real game, installed on this PC, and pushed.** Every join in the changed rooms changes screens at the right place, and every room loads with its creature routes. `screens@` keeps the player's lungs full and the room empty now, because he drowned in `DROT_G02`.

- **No floor sits level with the join between two screens any more.** The player stood half under the edge of the picture on the right pillar in `DEWL_D03`, and 23 other room versions had the same fault. `check_rooms.py` looks for it now: feet exactly at tile 37, 75 or 113, for three tiles or more. Feet at 35 or lower, or 39 or higher, are fine.
- **`DEWL_D04` is new, in both versions.** It was two screens high with the water's surface right on the join, so swimming changed the picture back and forth. It is one screen high now.
- **A pipe comes out the way it went in, everywhere.** `DEWL_D02` and `DEWL_D03` leave upward but came out of the walls of `DEWL_D04`, and eleven other pairs of rooms turned in the same way. 14 more room versions were changed for that: `DGUT_A08`, `D04` and `D08`, `DSLU_C02`, `E08`, `F07` and `H03`, `DMID_E05` (both) and `H03`, `DROT_F03` and `G03`, `DWWL_A01` and `B01`. `Hatch` in `Parts.cs` puts a pipe in the floor at the end of an alcove. `check_rooms.py` looks for this now, except at gates and shelters, whose doors are always in their sides. These 14 are installed too.
- **`DEWL_C03` has no live coil by the way in on the left,** in either version. No coil in the mod is within 8 tiles of a pipe.
- **The Forebear wears a scarf of old rope now,** with a loose end that swings, a tail that darkens to the tip and dark hands. The user picked it from three looks. `src/Forebear/ForebearScarf.cs` draws it over the game's own sprites. **The Heir has the same dark tail,** at the user's request, and it follows his colour as he eats. `src/Looks/DarkTail.cs` does that for both. `portrait@DWWL_A01` takes pictures of the Forebear in nine poses, `portrait@DEWL_D04` in water, and `heirportrait@DWWL_A01` of the Heir at three amounts of food. The `forebear` test, for resin, had been standing in a tunnel since `DGUT_A09` was resized, so it finds a wall by itself now, in `DWWL_D01`, and passes. Things that didn't work: a crossed harness looked like a letter A, because the head covers most of the chest, and dark feet looked like trousers. Installed.
- **Both slugcats have their own campaign menu pictures now,** supplied by the user. The originals are in `tools/menu-art`, and `python tools/menu_art.py` cuts them into four layers each and writes the scene files in `mod/scenes` and `mod/slugbase/scenes`. If the user sends a new picture, the hand-drawn outlines in that script have to be redone. `src/CampaignMenu/MenuMarks.cs` adds the neuron glow, which SlugBase leaves out, and makes the Heir's mark rust, because the game's pale one couldn't be seen on his sky; `StandInArt.cs`, which placed the Survivor's picture, is gone. The tests `menu`, `heirmenu` and `flatmenu` take pictures of the real menu: new campaigns, saves with the mark and glow, and the flat pictures setting. Installed. The sleep and death screens still use the game's own.
- **After his ending, the menu shows the Heir ascended,** at the user's request. `src/CampaignMenu/AscendedHeir.cs` repaints the Monk's picture in the Heir's colours while the game runs, so none of the game's art is in the mod. The Monk's own page keeps his. The tests `ascendedheirmenu` and `flatascendedheirmenu` show both. Installed.
- **The drift cell is written,** the last piece of climbing gear, and four lie in the Crown. **It is installed on this PC, but nobody has played with it.** `OUTLINE.md` says what it does, under milestone 11, and session 17 of the checklist is for it. `src/Gear/Drift.cs` has its numbers, `DriftCell.cs` is the thing itself, and `Drifting.cs` takes his weight away. `drift@ROOM` tried it in the real game in five rooms: a jump goes from 1.9 tiles to 7.9, it burns for 8 seconds, it fills in 90 seconds of sun and not at all in the shade, it is remembered as taken, and his weight comes back with and without the expansions. The sail seed asks how heavy he is now, instead of assuming, so the two work together.
- **All four story scenes are in,** since December 26: an opening for each slugcat, the lamp and the Heir's ending. SlugBase plays the openings by itself, from `intro_slideshow` in `mod/slugbase/forebear.json` and `heir.json`. `Beacon.cs` and `Ending.cs` ask for the other two through `StoryScenes.Next`. To change a picture, edit it in `tools/story_art`, paint it with `python tools/story_art/heir.py PAINTED` (or `forebear.py`, `lamp.py`, `ending.py`), then export with `python tools/story_art/scene.py PAINTED heir`. All 19 pictures were painted again on December 26 at the user's request, in the style of the game's own intro and ending: soft brush strokes, one warm and one cool light, bright edges, deep shadows and blurred things close by. The game's art was only looked at, and none of it is in the mod. `cats.py` holds both slugcats as round bodies that light falls on, to the proportions of the menu art. `brush.py` has the brushes and the light, and `places.py` has the clouds, rock, water and the rest. **Give the slugcats a different expression in every picture,** which the user asked for: `EYES` in `cats.py` has the ones to choose from. Darkened corners go in a layer of their own called "shade", because `StoryScenes.cs` makes every "glow" layer flicker. The user wants the old wall painting in the Heir's opening kept to the same design, flakes and all. `python tools/story_art/workshop.py PAINTED` paints the picture for the Workshop page. At 1280 x 720 it is `mod/thumbnail.png`, which the game also shows in its mod list. Steam wants it under 1 MB. The Workshop description is `description` in `mod/modinfo.json`, which the game sends to Steam on an upload (`RainWorldSteamManager.cs`), with `<LINE>` for a new line. All of this was installed on this PC on December 26, and so were the new coil rooms. The mod's id is `melons.downstream` and its author is Melons, both changed from Ryan on December 26 at the user's request. **Never change the id after the first upload:** the game's list of enabled mods goes by it. Nothing has been uploaded to the Workshop yet. The zoomable map is online at meloons.xyz/downstream: `python tools/map/web_copy.py <folder>` makes the light copy that goes in the `downstream` folder of the user's `meloons.xyz` repository, which Vercel publishes.
- **The credits after the Heir's ending open on "Rain World Downstream"** (`src/Screens/CreditsTitle.cs`), which the user asked for. It shows the game's own "Rain World" picture with our word under it, in the lettering of the Workshop picture, and `python tools/story_art/workshop.py credits` draws the word. Every other way into the credits keeps the title it had, and the Downpour team's own credits are left alone.
- **The Forebear waiting at the bottom of the shaft wears his scarf** and has his dark tail, since December 26. `Ending.cs` draws him itself, so he doesn't get either from `ForebearScarf.cs` or `DarkTail.cs`, and any new look for him has to be added there too.
- **Songs play as a region's name first appears** (`src/Screens/ArrivalSongs.cs`), on coming through a gate or starting a campaign, but not on waking up. They are the game's own songs. The user said on December 26 that the songs are good. `arrivehear@` tried one in the real game.
- **Still Water stands behind the East Wall and the tops of the spires** (`src/Looks/StillWater.cs`, drawn by `tools/still_water.py`): whole, leaning or fallen, depending on the save.
- **A Leviathan lives in `DSLU_G04`.** It comes in from the sea past the tower, and can't reach the way across. `eel@DSLU_G04` watches it.
- **The Forebear's story ends when he lights the lamp,** which the user decided on December 25. `Beacon.cs` flashes the key through twice, marks his save as finished the way the game does for its own endings, and opens the campaign menu on the Heir (`HeirUnlock.OpenOnHeir`). `lamp@`, `lampleave@` and `lampdie@` tried it in the real game at both towers. Installed on this PC on December 25. Five pictures go in between, painted by `tools/story_art/lamp.py`, exported by `scene.py` next to it, and played by SlugBase from `mod/slugbase/slideshows`, one file for each tower. `src/Story/StoryScenes.cs` queues them, and makes the light grow and the snow fall. The song, Halcyon Memories, was picked by name because the game's songs can't be opened outside it. The user said on December 26 that the songs are good. The pictures and scene are installed on this PC too. All four story scenes are listed picture by picture under milestone 12 in `OUTLINE.md`. SlugBase can play it from a file in `mod/slugbase/slideshows`, which `Beacon.End` would then ask for instead of the menu.

**The Heir's own versions of the west rooms and the Cable Canopy, December 25. Installed on this PC, and pushed.** 21 rooms of the Middens, the West Wall and the west spire have fallen further by his time, in both futures, and so have 11 more in the Canopy. The user thought two were too few there. `OUTLINE.md` lists them under milestone 10.

- **They are called `<room>down`** and are built by the same method as the room they replace, with `down` set, so a change to one usually changes both. The exception is the orb, `C06Fallen`, which draws the Forebear's orb and turns it 37 degrees about the hinge of its arm. The user drew how it should hang: both bars of the arm still on the orb, the top one torn off the wall, half of the strut jammed against the wall, and the other half sagging below it. The jammed half has to touch the wall.
- **`Slice.cs` gives them the look and the `Cuts` of the room they replace.** `check_rooms.py` does the same. `DWWL_C06DOWN` and `DWWL_D05DOWN` used to need gear when the original doesn't, but they have a way on foot now.
- **Three Canopy rooms have long jumps for a well-fed Heir,** which the user asked about. `heirleap@DCAN_C01` in `tools/playtest/run.py` measured what he can clear. `check_rooms.py` allows for 6 tiles, so a gap wider than that never counts as a way through, and there has to be another. `heirgaps@DCAN_B01` tries each gap at three amounts of food. Run it again if one of those rooms changes.
- **If a test in a room over a drop makes no sense, check that the player is alive.** Players start at 15, 25, which is open sky in `DCAN_B02`. He fell to his death before the test began, and it looked as if the camera had stopped following him.

**Every room checked against the user's own checklist, December 25. Installed on this PC, and pushed.** The user sent 14 questions a room has to answer, such as whether it can be done without one particular item, and whether there are two ways through that feel different. 219 rooms were checked, shelters and gates left out, and 54 changed. `Downstream room checklist (filled in).xlsx`, which is only on this PC, says what was wrong with each and what was done. It is the user's own file with the Rooms sheet filled in.

- **Both the rope and the sail are enough on their own now, on every climb.** Ten rooms needed one of the two, or both. Keep it like that: `climbs` in `check_rooms.py` allows both together, so to test one alone, leave the other out.
- **That is about the shape of the rooms, not what lies in them.** `DSPR_E02` takes four ropes and has two, and `DSPR_E05` has two as well. The user knows and is fine with it, because the east is for gliding and one sail does the whole climb.
- **A rope only bites within 38 tiles.** A gap or a hook in a ledge is often all a rope needs, without making the climb any easier.
- **The way behind a wall is always the slow one:** a crawl one or two tiles wide, never all the way up, so the view stays the main way.
- **Dens are at least 8 tiles from any way in.** When moving one, both versions of a room need it in the same place, and what lives there has to be able to walk or climb from it. `check_rooms.py` checks both.
- **Bare shafts** are for spears, ropes or resin, with fruit at the top. No two are quite alike, because the user dislikes shapes that look copied.
- **The first rope is in `DGUT_A01` now,** where nothing lives.
- **A strut one tile high is always drawn whole** (`Behind` in `Scenery.cs`). Other background has panels missing at random, which left the broken plates of `DSPR_E02` floating.
- **Tested by script in the real game:** every room loads in every era with its creature routes, 1,632 loads with none wrong. The 87 rooms that changed, the Heir's east rooms among them, change screens at the right place at every join. All 15 outside tests pass and `check_rooms.py` has no complaints at all. **Nobody has played them.**
- **In `screens@` a creature can kill the slugcat,** who is held still, and then the rest of that run is skipped. Look for `LOST`, and run what is left again.

**The Heir's own versions of the east rooms, December 25. Installed on this PC, and pushed.** 15 rooms of the East Wall and 6 of the east spire. `OUTLINE.md` lists them with the others. The user asked for a different kind of damage from the west's: water and storms instead of old rust.

- **They work like the west ones.** The ring has its own method, `C06Fallen`, because it moved instead of breaking. `TippedDish` in `Parts.cs` draws a dish at an angle with a clean edge. `Tip`, which turns whatever is already there, leaves ragged edges on anything thin and curved.
- **`DEWL_A03` has salamanders for both Heirs** instead of mice or a white lizard, because its lower hall is under water.
- **`DEWL_A02DOWN` is in `LATER_GEAR`** in `check_rooms.py`. The Forebear's version can't be climbed on foot either, but the script skips that room.
- **The Sluiceworks still have the Forebear's shapes** for both Heirs.

**New sizes and new screens for all 120 wide rooms, December 25. Installed on this PC that morning, and pushed.** The user wanted screens to change where the game's do, each one framed around its middle, and every room a whole number of screens wide and high.

- **Rooms are a whole number of screens now.** In the game 99% of neighbouring screens are exactly 1020 pixels (51 tiles) apart sideways, so ours are too. In tiles that is 68, 119, 170, 221 or 272 wide. The 17 rooms that are 204 wide have four screens 907 apart, which is 89% of a step, and the user is fine with about 90%. Upwards it is 38 tiles a screen, as before. **Keep new rooms to these widths.**
- **The 99 rooms that were 136 wide had a second screen only two thirds of a step on.** 98 of them lost 17 columns and are 119 now. `Cuts` in `tools/RoomBuilder/Framing.cs` lists which columns, counted in the game's own positions, and `Layout.Cut` takes them out after a room is drawn, moves its pipes and everything in it, and mends the slopes at the seams. Columns only come out of rock, floor and empty air, never out of a real jump, so nothing got easier. `DEWL_C06` went the other way, to 170, with its ring in the middle (`Layout.Widen`).
- **So the code for a room 136 wide still draws it 136 wide.** Take positions from the finished room file, not from the code, and look at `Cuts` again after changing the shape of such a room.
- **Screens overlap, so the game itself moves on sideways,** 171 pixels before the side of the picture. `ScreenSwitch.cs` only helps up and down now.
- **Rooms that stayed lopsided were changed:** `DEWL_B01`, `C01`, `C05` and `C06`, `DWWL_C01`, `C05`, `D01` and `D04`, `DSPR_E04` and `W04`, `DMID_E01`, `DROT_G02` and `DROT_H01`, which has a new hall over its last pillar. The rest have far-off towers in the empty sky, masonry hanging from above, or steeper banks. The eight outside climbs (`DWWL_B01`, `C02`, `D02`, `E01` and `DEWL_A02`, `C02`, `D02`, `E01`) may keep to one side, for the view.
- **Tested by script in the real game:** `screens@` crossed all 552 joins of 114 rooms at the right place (the other six are Heir versions with the same screens). It takes several rooms of a region at once now, `screens@ROOM+ROOM`. Every creature route was worked out again and fits, all 15 outside tests pass, and `check_rooms.py` has only its two old complaints about `DEWL_A01`. **Nobody has played the new sizes.**
- **The maps of the regions are redone, but the zoomable one in `map/` is from before.** Its session has to run again.

**The sailback, last, on December 25.** It is written, lives on both walls, and is installed on this PC and pushed, but nobody has played with it. What it does is in `OUTLINE.md` under milestone 11, and session 16 of the checklist is for it.

- **It has none of the game's own thinking or paths,** like batflies. `Sailback.cs` is the breed and `Soaring`, its numbers. `Airways.cs` reads the room once, for its updrafts, ledges and the way through the air, and knows nothing about the game, so it can be tested outside. `SailbackBody.cs` flies, and `SailbackGraphics.cs` draws it from points in three directions.
- **Its back is one of the game's climbable vines,** as hung ropes are, so getting on and holding on are the game's own. The jump off is ours (`Launch`), because the game's own jump from a vine is only a push.
- **It never shoves anyone** (`CollideWithObjects` is off while it lives). With that on, it would knock away anyone trying to land on it. Weapons don't look at that setting, so they still hit.
- **`Newcomers.cs` puts it in its rooms.** A new home needs a den, updrafts and ledges beside them, which `tools/tests/sailback.ps1` checks.
- **`sail@ROOM` in the playtest** watches its rounds, gets on from a ledge with real buttons, rides until it rolls over, leans both ways and jumps off. `sailhit@ROOM` does a spear, a rock, dying and the rain.
- **It has been through all of that in the game** in each of its four rooms, and as the Heir in `DEWL_C06`. It once got stuck in the two-tile shaft there, so `Easy` in `Airways.cs` turns down ledges it could only squeeze to. All 15 outside tests pass.
- **The playtest now unpauses itself.** A key press or click in its window used to pause the game, and the scene ran on with nothing moving.

**The empty timer, also on December 25** and also installed and pushed. `Screens/HighTimer.cs` tells the game which rooms are above the clouds, and the game draws the rest. The outline has it under milestone 6. `timer@ROOM` in the playtest shows how it is drawn.

**The linewalker, earlier on December 25.** It is written, in the Canopy, installed on this PC and pushed, but nobody has played with it. What it does is in `OUTLINE.md` under milestone 11, and session 15 of the checklist is for it.

- **It is a creature of our own,** not a changed lizard. `Linewalker.cs` is the breed, how the game makes one, and `Dinner`, its numbers. `LinewalkerBody.cs` moves, `LinewalkerAI.cs` decides, `LinewalkerGraphics.cs` draws and `Line.cs` is anything it can eat. It borrows the blue lizard's costs and so its routes, and nothing had to be baked again.
- **World files can't name a new creature,** so `Futures/Newcomers.cs` puts it in its rooms: `A02`, `B04`, `C02` and `D03`, or `A02`, `B02` and `D03` for the Heir.
- **Never give it a room that needs ropes to get through,** such as `E01`. It never leaves its room for the same reason.
- **The game only counts creatures it knows as able to hold a slugcat,** so `Catch` sets `dangerGrasp` by hand. Without that he couldn't stab free.
- **`walker@ROOM` in the playtest** (or `heirwalker@`, `heireastwalker@`) follows the one that lives in a room through all of it: a day's meals, the warning, the catch and throw, letting go in time, two ropes, a rock and spears. `walkerhit@ROOM` does stabbing free, a spear from afar, one of the Forebear's old ropes, and the rain. Every home in both eras has been through it, and all 13 outside tests pass.
- **It remembers which tile its feet are on** (`standing`). Its body is a tile higher, and going by that left it stuck at the foot of poles.

**The Rootdeep is less than half as bright as it was.** This was asked for on December 25, and is installed and pushed too. `Dark` in `Rootdeep.cs` sets the game's Darkness effect, more of it further down. Three things to know: the effect leaves water alone, so the region has its own palettes with dimmer water; rooms with the VoidMelt shimmer (`H03`, `C01`, `E01`) ignore it, so theirs are dark all over; and the Heir's fog is gone there, because it has a seam that shows in the dark. `tools/palettes.py` makes the palettes.

**The rest of the Gutterlands, earlier on December 24.** 31 rooms and the gate to the Rootdeep are written, drawn, installed on this PC and pushed, but nobody has played them, and so are the repairs under them. `OUTLINE.md` has the ways through them under milestone 5b, and session 12 of the checklist is for them.

- **They are in four files,** `GutterlandsTerraces.cs` (`D`), `GutterlandsDrains.cs` (`E`), `GutterlandsCisterns.cs` (`F`) and `GutterlandsMarsh.cs` (`G`), all part of the same class as `Gutterlands.cs`.
- **Region names now wait for the view,** and parts of the Gutterlands and the Middens have names of their own. It was asked for: only where it adds to the reveal, not everywhere. `Named` and `Quiet` in each region's file say which, and `OUTLINE.md` lists them under "Names on the way in".
- **Eight older rooms were changed and redrawn** for the new doors: `DGUT_A05`, `A07`, `A08`, `A09`, `B01`, `B03` and `C01`, and `DROT_A03`.
- **Repairs from playing:** `DCAN_C02` has a way through the struts. `DWWL_E01`'s blocks can be got onto and it has a fifth spool, and `DWWL_E03` can be climbed. The route check had allowed jumps nobody can make, so it was corrected against the game's own jump, and the 14 other rooms that only passed because of it were mended.
- **The screen now moves on in time.** `src/Screens/ScreenSwitch.cs` gives our regions the camera rule the original regions have. `screens@ROOM` in the playtest crosses every join of a room and says if it was late, and `oldscreens@ROOM` does the same without the fix.
- **Poles are solid.** The effects that wear surfaces away were eating through them. `Scenery.cs` now keeps those off the front layer beside a pole, and 185 rooms were redrawn. `tools/weather_poles.py` then adds small bumps to their sides, straight onto the finished pictures. `build_rooms.sh` runs it by itself. The game's poles are the same: always a solid middle, with bumps on the sides, and hardly any in Five Pebbles.
- **The Twin Spires' map was empty in the game,** because the picture didn't reach down to where the game counts from. `WorldFiles.cs` now leaves that room, and `check_rooms.py` checks it for every region.
- **Loose rocks and spears.** Every room had been written with none. They now use the game's usual amount, about two or three to a screen with a spear one time in five, and `Loose` in `RoomFile.cs` thins them out in rooms with a lot of flat floor. The game scatters them when a room is first entered in a cycle. This applies to every region.
- **The scavengers' graffiti** is the user's own drawing. The full-size pictures are in `art/scavenger-graffiti`, `python tools/make_graffiti.py` makes the 120-pixel ones in `mod/decals`, and `Settlement.cs` puts them up as the game's own decals. They need a flat wall that is all in view: `check_rooms.py` finds any that the edge of the screen cuts off. The old paintings were inside rock, so nobody could see them.
- **The new ending works.** `heirending@DROT_E01` in the playtest falls down the last room by script, meets the Forebear and reaches the credits. Playing it that way led to four changes: the Heir is drawn down the line of the symbols, because he used to land on a ledge; the shaft fades to the game's dark palette 22 (`Dusk` in `Rootdeep.cs`), so that the lights show; he walks the last steps and stands beside the Forebear; and they have longer together before the white. The game's own "Darkness" effect did nothing there.
- **The scripts are done with everything built so far.** `check_rooms.py` is clean for all 266 rooms, apart from two old lines about `DEWL_A01`. Every room has creature routes, and all 12 tests pass. The game itself has loaded every room in every era, with the sluice shut and open, 1,632 loads in all with none wrong.
- **The playtest now uses the project's own decals, palettes and slugcats,** not only its rooms. Before that it showed the installed copy's, so new pictures were missing and colours were old. `heirruinview@ROOM` shows a room after a Forebear the scavengers hated.
- **`build_rooms.sh` can stop at once with "a user-mapped section open".** Another program had a room file open. Nothing is drawn, so run it again.

**The rest of the Middens, earlier on December 24.** 31 rooms and 4 shelters are written, drawn, installed on this PC and pushed, but nobody has played them. `OUTLINE.md` has the ways through them under milestone 6, and session 11 of the checklist is for them.

- **They are in four files,** `MiddensDiggings.cs` (`E`), `MiddensYard.cs` (`H`), `MiddensStreet.cs` (`F`) and `MiddensHalls.cs` (`G`), all part of the same class as `Middens.cs`.
- **Miros birds need two things.** With Remix or The Watcher on, the game reads `Room_Attr` lines in the region's `properties.txt`, which come from `Attractions` in `Middens.cs`. Without them it has a fixed list of rooms, which `Creatures/MirosTunnels.cs` adds ours to. They also need a side opening at least 5 tiles high. They are the Forebear's only, because the plan moves them into Still Water's wreck for the Heir.
- **`DMID_H02EAST` and `DMID_H07EAST`** replace the crane and the last heaps for the east Heir.
- **Eight older rooms were changed and redrawn** for the new doors: `A01`, `A02`, `A03`, `A06`, `B01`, `B03`, `C01` and `C03`, with the east versions of `A06` and `B01`.
- **The scripts are done with it.** Every room has routes and loads in the real game in every era, all 12 tests pass, and `view@` pictures of `G01` and `G02` show a Miros bird coming in through the open end. `view@` now says where the birds may go, and waits for one in rooms meant to have them. The setup without Remix was only checked by reading the list, not by playing.
- **13 rooms were drawn twice.** The yard had almost nothing behind it, and the sieves in `E03` hung in the air.

**The Cable Canopy, earlier on December 24.** All 22 rooms, 3 shelters and four gates are written, drawn, installed on this PC and pushed, but nobody has played them. `OUTLINE.md` has the way through them under milestone 9, and session 10 of the checklist is for them.

- **It is one region, `DCAN`,** in `CableCanopy.cs`. `Strand` lays a cable from one point to another with a sag, `Stay` is for steep ones, and `Ring` for loops. Tiles marked `Cable` in a layout are drawn as bundled pipes.
- **`Distant` in a layout is what can be seen far off,** and is only for looks. The far cables and both walls are made with it.
- **Four older rooms were changed and redrawn** for the gates: `DGUT_B02`, `DMID_B02`, `DWWL_C06` and `DEWL_C06`. The den in `DWWL_C06` moved up one floor.
- **The third failed gate is in,** `GATE_DWWL_DCAN`, after a west ending. In `FailedGates`, `Climbed` says which ending breaks a gate.
- **`DCAN_C01DOWN` and `DCAN_D01DOWN`** replace the two long spans for the Heir in both futures.
- **Every danger music bank that suits is now used up.** This region has Outskirts'. A new region needs a look at what else the game has, because `sounds.ps1` wants a different one for each.
- **The scripts are done with it.** Every room has routes and loads in the real game in every era, and all 12 tests pass. `view@` pictures show the far walls, the core with its centipedes and the Heir's fallen spans working. The third failed gate passes its tests, but nobody has seen it in the game.
- **Ten rooms were drawn twice,** because pieces hung in the air with nothing holding them, and the mast in `E01` had a row of matching yards. Look for that before showing anyone.
- **The linewalker, the creature planned for here,** came a day later. It is at the top of this list.

**The Twin Spires, earlier on December 24.** All 18 rooms and both gates are written, drawn, installed on this PC and pushed, but nobody has played them. `OUTLINE.md` has the west spire under milestone 6 and the east one under milestone 9, and session 9 of the checklist is for them.

- **The stand-in towers are gone.** `DWWL_T01` and `DEWL_T01` are deleted, and the lamps, the painted key and the Heir's start are in `DSPR_T01` and `DSPR_T02`. A save whose Heir was still in a stand-in is moved to the real one, in `TowerRooms.Start`. Installing only copies, so the old rooms' files stay in the installed mod, where nothing uses them.
- **Both are one region, `DSPR`,** in `TwinSpires.cs`. The halves don't connect. It has its own map, so its cloud heights are separate from the walls'.
- **The gates cost the Heir 1 both ways,** the one exception to the rule that a gate is dear one way for each of them. `futures.ps1` checks it.
- **They follow the walls' rules** on floors and on inside being harder, which nobody asked for here by name.
- **The scripts are done with them.** Every room has routes and loads in the real game in every era, and all 12 tests pass. `view@` pictures show the clouds, coils, lanterns and painted key working. The clouds are thick at the foot and drop out of sight towards the top.
- **Three rooms were drawn twice.** `W02` first looked the same as `E02`, `E07` the same as `W07`, and `W03` was random blocks. Look for that before showing anyone.
- **`PlayTest.cs` now finds regions that were never installed.** Before that, a photo of one showed an empty sky, because the game loaded the room without its region.

**The rest of the West Wall, on December 24.** All 22 rooms are written, drawn, installed on this PC and pushed, but nobody has played them. `OUTLINE.md` has the way through them under milestone 6, and session 7 of the checklist is for them.

- **The scripts are done with it.** Creatures have routes through every room, all 12 tests pass, and every room loads in the real game for both slugcats in both futures.
- **The clouds work.** `view@` pictures show thick cloud from `D05` and `D01`, and clear sky above it from `E01` up. If they need changing, use `CloudsFrom` and `CloudsTo` in `WestWall.cs`.
- **The open rooms from `C02` up have no floor on purpose,** the orb room `C06` included. Only ledges at the doors are left, and what has to be walked across. Falling past them kills. It was asked for, and the game's own Wall is the same.
- **The outside is meant to be the main way up, for the view, and the inside the harder one.** So the inside is dark, holds dropwigs, spiders and centipedes, and has little food and no ropes or sails. The middle shelter, `S02`, is on the outside climb `C02`. Whether it really plays harder is for session 7 to say.
- **`check_rooms.py` was too generous, then too strict.** It counted sloped ceilings as footing. It now doesn't, and knows wall jumps instead. That found three corners in the new rooms that were too far to jump, now fixed with poles. It still complains about one step in `DEWL_A01`, 4 tiles up from a pole, which has been climbed in the game.

**The rest of the East Wall, later the same day.** All 21 rooms are written, drawn, installed and pushed as well, and not played either. The way through them is under milestone 9, and session 8 is for them.

- **It follows the West Wall's rules:** three shelters, no floors in the open rooms from `C01` up, outside for the view and inside for the challenge. Nobody asked for that on this side by name, so check it is wanted.
- **What makes it different** is that this side still works. Outside it is climbed by updraft more than by rope, with water running off everything. Inside it is lit, with live coils and weak gravity.
- **Coils are the game's own `ZapCoil`, drawn with its own coil pieces** since December 26, because the user thought they looked odd on plain brick. `Layout.Coil` makes one, three tiles thick and an even number long, and `Layout.Hub` the five-tile hub that holds an end of it. A hub stands one tile proud and is safe to touch. Coils let into a wall have no hub, because it would be in the way of a tunnel or a climb. `Scenery.cs` sets them in metal, puts machinery on the wall behind and keeps moss and black off them, and `Lighting.cs` always lights them. A room's cuts must not go through a hub, which is why the columns are listed one by one. Only the top and bottom of a wide one kill, or the sides of a tall one. `check_rooms.py` knows this and won't count one as footing. Anything alive dies on them, lizards included, so some may be found dead in `C03`.
- **Running water is tile code 8,** from `Falls` in a layout. The game draws it down to whatever is below.
- **The thin wall along the sky** in `DEWL_A02` and `DEWL_B01` is gone.
- **The scripts are done with it as well.** Every room has routes and loads in the real game in every era, and all 12 tests pass. `view@` pictures show the coils, falling water, reservoir and clouds working.

### Next, in this order

1. **Play session 7, the West Wall.** On another PC, pull and install first.
2. **Play session 8, the East Wall.**
3. **Play session 9, the Twin Spires, session 10, the Cable Canopy, session 11, the rest of the Middens, and session 12, the rest of the Gutterlands.**
4. **Build the missing rooms.** None of the 246 are left.
5. **When someone is next in the game, look at what the checklist didn't cover.** That is the ending with Downpour off, the key staying the same after a death before the first sleep, rimecoats in dens the Forebear emptied, gate costs on the Heir's map, the rimecoat's voice, and the new shapes of `DMID_B02` and `DMID_C02`.
6. **The smaller mistakes in `AUDIT.md`'s tables are fixed,** apart from four that say why not. Look out for a rimecoat that stays out after the cycle ends.

### Room changes made on December 24

Sessions 4 to 6 of the playtest pass through most of these, and nothing was reported wrong. Nobody has commented on the shapes themselves.

- **No more plank floors across the join between two screens.** `DROT_E01`, `DROT_A01`, `DMID_B02`, `DMID_C02`, `DSLU_B01`, `DSLU_C02` and `DGUT_A09` were reshaped instead. The passage narrows where the screens meet, there is rock a few tiles under the gap, and the way on is off its end or down a pole. `check_rooms.py` now also checks the longest fall at the lowest water the sluice can leave.
- **No more holes just past the side of a screen.** The one in `DMID_A06` is at x=61 in both versions, well inside the first screen. The same fault was in `DGUT_A06`, `DGUT_B02` and `DGUT_A09`, and is fixed there too. `check_rooms.py` now looks for it within 5 tiles of a join.
- **`DEWL_A03` is darker** for the Forebear and the east Heir, half mixed with the palette of the game's own mouse rooms. A room's palette is what sets how brightly mice glow, not the Darkness effect. The west Heir has no mice there, so that future is unchanged.

### Known bugs and open questions

- **The Heir's gate at the foot of either wall costs 3 karma. Check he can't get stuck above it.** His first gate, out of the spire, costs 1 as planned. This one is `GATE_DMID_DWWL` in the west and `GATE_DSLU_DEWL` in the east.
  - He starts at karma 1, so he needs two good sleeps in a row, at 3 food each. He now has the spire's food and shelter for that as well, and the rest of the wall's.
  - The West Wall was the tight one when it was tested: 9 fruit, one shelter and two white lizard dens. A fruit takes 2 to 3 cycles to grow back. On paper that is enough, and on December 24 the west Heir got through without commands. The East Wall has 29 fruit and two shelters.
  - It is number 27 on the checklist, which passed in the west, most likely before creatures had real routes. The east Heir also finished his campaign, in session 5, but nobody noted how hard his first gate was. If he can get stuck, that is a bug, but ask before making the gate cheaper.
- **Rain couldn't kill in the open from 0.4.0 until 0.10.0, so earlier difficulty testing doesn't count.** Every one of the mod's rooms asked for a strength of exactly 0.5, and it has to be above that. That includes the playthrough of 0.5.1.
- **Resin lying in grass in a dark room is only partly visible.** Not fixed.
- **The map in `map/` is from 0.12.0.** Remake it only when asked.

## Audit

### Which code was written without the decompiled source

| Versions | Decompiled copy? | Code |
| --- | --- | --- |
| 0.3.2 to 0.5.1, on the old PC | Yes, according to `OUTLINE.md`. Nothing records which hooks were checked against it | `History/`, `Eras/`, `Heir/`, `CampaignMenu/`, the ropes, sails and updrafts in `Gear/`, `Towers/Beacon.cs` |
| 0.5.2 to 0.10.1 | **No.** Method names and pieces of compiled code were read straight from the game's DLL | All of `Gate/`, `Sluice/` and `Futures/`, `Towers/TowerRooms.cs`, and later changes to `Beacon.cs`, `Era.cs` and `HistoryStore.cs` |
| 0.11.0 onward | Yes | `Creatures/`, the resin in `Gear/`, `Sounds.cs`, and changes to `Newcomers.cs` and `ForebearHistory.cs` |

So the riskiest code is the middle row, but start with save data whichever row it is in, because mistakes there ruin campaigns.

### Where to start

1. **Save data:** `HistoryStore`, `SlotProgress`, `ForebearHistory`, `SpearRecorder`, `Stashes`, `PlacedRopes`, `LizardDens`, `ScavengerStanding` and `Era`. Compare each with `SaveState`, `PlayerProgression`, `RegionState` and `DeathPersistentSaveData`.
2. **Creature spawns:** `LizardDens`, `WaterCreatures` and `Newcomers` all hook `WorldLoader.GeneratePopulation` and edit the same list. Check that they work in any order, and that the game's counting of who respawns survives it.
3. **Gates:** `HeirGates`, `FailedGates` and `DeepGate`, against `RegionGate`.
4. **Everything else in the middle row.**

Things noticed while reading, none of them tested:

- Lighting the lamp locks in whatever was done that cycle, even though he hasn't slept. Decide whether that is wanted.
- Cling resin isn't in the list of things that last in a stash (`Stashes.Lasts`), though ropes and sail seeds are. It may just have been missed in 0.11.0.

## Setting up the other PC

1. Install Rain World from Steam, then subscribe to these on the Workshop and run the game once:
   - SlugBase (2933196558), required
   - Dev Console (2920528044), for testing. The mod runs without it, but the build needs it
2. Install Git for Windows, which includes the bash that the room script uses, the .NET SDK (8.0 was used), the .NET Framework 4.8 Developer Pack, and Python 3.
3. Open PowerShell in the folder where you want the project, and clone it. The repository is private, so Git asks you to sign in to GitHub the first time:

   ```powershell
   git clone https://github.com/MelonIs45/downstream-rain-world.git
   ```

4. Quit Rain World, then build and install:

   ```powershell
   dotnet build src/Downstream.csproj -t:Install
   ```

   If Steam's library isn't in `C:\Program Files (x86)\Steam`, add its location:

   ```powershell
   dotnet build src/Downstream.csproj -t:Install -p:SteamApps="D:\SteamLibrary\steamapps"
   ```

5. Turn on SlugBase, Dev Console and Downstream in the game's Remix menu.

**Not in this repository:** campaign saves, Rained, and the decompiled copy of the game used for looking things up. You only need Rained to redraw rooms, because the finished pictures are included.

### Switching between PCs

Nothing syncs by itself. Before starting work, get the latest version:

```powershell
git pull
```

When you stop, commit your changes and push them, or ask Claude to do both:

```powershell
git add -A
git commit -m "What changed"
git push
```

Then build and install again on the PC you moved to, because the built mod isn't in the repository.

### Rained, for changing rooms

Version 2.5.1 was used, with its tile data downloaded from inside the app, about 4.7 GB in all. Either set it up again or copy the whole folder across. If you copy it, open it once and check the data folder in its settings, because it remembers the old PC's full path.

### The decompiled game

It is only for reference. On the current PC it is in `C:\Users\ryanp\Documents\CS\Claude\rw-decompiled`, next to this project, and matches the installed game, v1.11.8. The `Documents/rea/rainworld-decompiled` folder that `OUTLINE.md` mentions was on the old PC. To make one, install `ilspycmd` (some versions install it as `ilspycmd.cmd`) and run it on `RainWorld_Data\Managed\Assembly-CSharp.dll` in the game's folder. Keep the result out of this repository, because it is the game's code.

## Everyday commands

Run these from the project folder.

| To do this | Run this |
| --- | --- |
| Build and install the mod | `dotnet build src/Downstream.csproj -t:Install` |
| Test the mod outside the game | `powershell -ExecutionPolicy Bypass -File tools\tests\run_all.ps1` |
| Try new gear and creatures in the real game, with saving blocked (about a minute a scene) | `python tools/playtest/run.py <steamapps folder> <output folder> forebear heir`. The top of that file says how to build it first |
| Redraw every room (about an hour and a half) | `bash tools/build_rooms.sh <Rained folder> <work folder>` |
| Redraw some rooms | the same, followed by room names such as `dgut_a01 dgut_b02` |
| Check every room | `python tools/check_rooms.py <work folder>`, then a region such as `dmid` to check only that |
| Work out creatures' routes, with the game closed | `python tools/bake_rooms.py <steamapps folder> <work folder>`. It does the rooms that need it, or name some, or say `all`. The top of that file says what to build first |
| Check in the real game that every room's routes fit, at every water level | `python tools/playtest/run.py <steamapps folder> <output folder> paths heirpaths` |
| Take a picture of every screen of a room in the real game | `python tools/playtest/run.py <steamapps folder> <output folder> view@DWWL_E02`, or `heirview@` or `heireastview@` for the Heir |
| Redraw the region map | `python tools/region_map.py` |
| Make the zoomable map of every room, with the game closed (about 9 minutes) | `python tools/map/build_map.py <steamapps folder>`, then open `map/index.html`. The result is in the repository, so commit it only now and then: each new version can add up to 250 MB |

- The **work folder** can be any empty folder outside the project. The room check compares the finished rooms with what Rained left there, so redraw every room into a new work folder before checking them all.
- For the tests, a Steam library somewhere else goes in `$env:STEAMAPPS`.
- To see a room in the game's colours without starting the game: `RoomBuilder.exe preview <room> <folder of pictures> <palette image> <output image>`, then optionally a second palette and how much of it to mix in. With a second palette but no amount, each screen fades as it does in the game: use `mod\palettes\palette74101.png` and the game's palette 29, from its `StreamingAssets\palettes`. `tools/palettes.py` makes the first one.

In the game, Dev Console has:

- `downstream_history`: lists everything recorded, locked and inherited
- `downstream_forebear finished west` (or `east`): ends the Forebear's story from anywhere
- `downstream_key`: the five symbols that open the deep gate in this campaign
- `downstream_sluice open` (or `shut`): sets the great sluice in this campaign
- `downstream_future`: the Heir's weather, which gates have failed, and how cold he is
- `downstream_middens town` (or `camp`, `ruin`): sets what became of the scavengers
- `downstream_give rope` (or `sail`, `resin`, `cell`): drops climbing gear
- `downstream_wall`: goes to the old test wall. Only works in Outskirts

## How it fits together

- `src/`: the mod. `History/` records what the Forebear leaves behind, `Gear/` is ropes, sail seeds, updrafts, cling resin and drift cells, `Creatures/` is the rimecoat, the linewalker, the sailback and letting Miros birds into the Middens, `Towers/` is the lamp and where the Heir starts, `Gate/` is the key, the deep gate, the ending and the Heir's gate costs, `Sluice/` is the great sluice, the water it changes and the creatures' routes for each level, `Screens/` is when the camera moves to the next screen and where the cycle timer is empty, `Futures/` is the Heir's weather, the broken gates and what became of the scavengers, and `Eras/` picks which version of the world each save uses.
- `mod/`: what gets installed. Everything under `mod/world` and `mod/modify` is generated, by RoomBuilder or `tools/bake_rooms.py`, except `world_su.txt` and the two `su_c04_settings` files, so change the generator and not the files.
- `tools/RoomBuilder/`: `Gutterlands.cs` and `Middens.cs` with the four files beside each, `CableCanopy.cs`, `TwinSpires.cs`, `Rootdeep.cs`, `Sluiceworks.cs`, `EastWall.cs`, `WestWall.cs` and `Slice.cs` hold the room layouts and creatures, `Parts.cs` the pieces they share, `Journey.cs` how far along each room's colours are, `Scenery.cs` the materials and plants, and `Lighting.cs` the sunlight.

A Forebear's history goes through three stages: **recording** in his own save, so dying undoes it, **locked** in the save slot when he lights the lamp, and **inherited** when an Heir's campaign starts. An Heir never sees a newer history until his campaign is restarted.

## Decisions already made

- Never soften the difficulty.
- Install, commit and push only when asked. Work goes straight to `main`.
- Hidden tunnels stay hidden, and the cables in front of rooms and the random plants stay as they are. The flooded tunnel in `DGUT_A05` is meant to be there.
- When a room fix is asked for, apply it everywhere the same thing happens, and add it to `check_rooms.py` if it can be checked.
- Danger music is borrowed from the game, one set per region, the same in both eras. Each kind of place keeps one background sound in both eras, because the Heir is meant to recognise it. Only the second sound changes.
- Resin only lies on solid ground, because it falls through catwalks when bumped.
- Nothing goes on the Steam Workshop until every milestone is done.
- Any two regions share one connection at most.
- Regions sit where the region map puts them: the Middens and the West Wall to the west of the start, the Sluiceworks and the East Wall to the east. The way on leads that way too.
- A region's name shows in its first room, unless waiting makes a better reveal. Shelters and gates have no name.
- Regions should feel organic and loop back on themselves, not run in a line or look like boxes.
- The Gutterlands start out like Garbage Wastes, but aren't a copy of it. The dump, the drains, the rooftops and the works near the gate are each built of different things.
- Colours are one long blend for the Forebear, from the brown of Garbage Wastes to the dusty colours of whichever wall is nearer. Parts of a region don't get palettes of their own.
- The Middens are open and rolling above ground, with scaffolding, and crooked burrows below. Every camp can be gone around.
- Rooms are built from passages, with rock to go round, a second way through and pockets to find. How tight they are varies: a few are big and open, some are nearly all crawlways.
- Exits open within 3 tiles of the edge of the screen, and nobody falls further than they can see. `check_rooms.py` checks both everywhere but the wall.
- A shelter's door faces the way you arrive. The room tool turns it by itself, and `check_rooms.py` checks it.
- Gear is explained by meeting it somewhere safe first, not with text.
- The Heir ignores Downpour's "unlock all campaigns" setting on purpose.
- If the Forebear lights both lamps, the last one counts.

## Things that didn't work

- **The same floating slab for every step of a climb.** The West Wall's three tall climbs were drawn that way first, and it was noticed at once. Give each climb its own kind of footing.
- **Copying Garbage Wastes closely, and big caves with ledges floating in them.** Both were played in 0.5.1 and rejected. Compare new rooms with the game's own first.
- **A palette for each part of a region.** Replaced by one long blend.
- **Plank floors to stop blind falls.** They looked unnatural and blocked a drop people wanted to take. Reshape the room instead.
- **Rained's "Dirt" material.** It leaves white specks.
- **Two updrafts that touch.** They make one free ride up the wall.
- **Steps two tiles high near dens.** Creatures can't get over them, so use one-tile steps or slopes.
- **Letting the game pick where the rimecoat hides.** It keeps choosing again, and the lizard never settles. `RimecoatAmbush.FindSpot` picks instead, and `Creeping()` allows for the moments when the game drops out of a crawl.
- **Giving background sounds the same volume.** The recordings differ by over 25 dB, so thunder, howling wind and caves are turned down to let the rest be heard.
- **Installing while rooms are still being drawn.** The pictures and the walls then don't match.

## Things that cost time to find out

- **After an install, the game stops at a box asking to reapply the mods** the next time it starts, and waits for a click. In-game tests hung there until the script learned to skip it. If you see it yourself, press OK.
- **Draw rooms in one Rained run at a time.** Each takes about 10 GB of memory, and two at once nearly used up 32 GB.
- **PowerShell ignores case in variable names,** so `$K` and `$k` are the same. This broke several tests.
- **`check_rooms.py` should only complain about `su_walltest: not rendered`.** That room was never redrawn.
- **Have Steam running for in-game tests and the map.** Without it the game can't see Workshop mods, and rebuilds its `mergedmods` folder without them or our regions. `run.py` puts that folder back, but `build_map.py` doesn't. Starting the game through Steam and reapplying mods also mends it.
- **In-game tests go through `tools/playtest`.** It blocks saving, checks the save files afterwards, and gives the game a copy of the rooms, because the game writes into room files it loads.
- **After changing a room's walls or water, run `tools/bake_rooms.py`.** The game only works out creatures' routes fully with a developer setting on, so rooms have to come with them. RoomBuilder keeps a room's routes if its walls and water are the same, and clears them if not. The `routes` test fails until they are redone.
- **Routes only fit one water level.** Rooms the sluice changes have a copy for each other level in `mod/world/downstream-water`, and `WaterPaths.cs` picks the right one. The wrong one can stop a room from ever finishing loading.
- **Anything that changes tiles while a room loads has to be in its routes too.** The great sluice's gate and the deep gate are, in `Bake_LoadFromDataString`. Everything else waits for `readyForAI`.
- **Close the game before installing,** or it keeps the mod's file locked.
- **Version numbers** are in both `src/Plugin.cs` and `mod/modinfo.json`. Change them together. A new version is also what makes the game merge the region files again.
- **SlugBase matches save keys by how they start,** so no key may begin with another. A test checks this.
- **Rained reports success even when it fails.** `build_rooms.sh` looks for the results instead. A crash message at the very end of its log is harmless if the line above says `0 failed`.
- **Rained's `placeTile` doesn't work from the command line,** so `build_levels.lua` fills in tiles itself. Its scripts can't set the light either, so the script swaps in a painted light map. Without one, every surface is evenly lit.
- **Rain only kills above a strength of 0.5.** `check_rooms.py` checks that every room is over it.
- **The game's cold works in any room whose danger type is `Blizzard`,** not only in Saint's campaign. It needs Downpour or The Watcher.
- **New players appear at tile (15, 25)** of the starting room, so it has to be open there.
- **`exceptionLog.txt` and `consoleLog.txt` are wiped each time the game starts,** so copy them before restarting. Lines the mod writes itself are in `BepInEx\LogOutput.log`.
- **Scavengers and lizards mostly don't jump.** Poles have to touch the ledges they lead to, or creatures get stuck in their dens.
- **The Middens and the West Wall are written back to front.** Their code runs from left to right, and `Slice.cs` swaps left and right for the whole region, so "right" there is west in the game. Gates are already the right way round.
- **A gate whose first-named region is on the right needs `SWAPMAPSYMBOL`** in `locks.txt`, or the in-game map shows the wrong side's karma. `check_rooms.py` checks this.
- **The game measures a region's map from its lowest corner or from 0,0, whichever is lower,** because the den for things off screen is at 0,0. A region that is all above that needs the empty space in its picture. Its height can't just be lowered, because the clouds go by it.
- **Gates and shelters need exact shapes,** because the game draws their doors at fixed places. The numbers in `Slice.cs` match the game's own rooms.
