# Handoff

Last updated on December 26, 2026, for a session that remembers nothing.

- [OUTLINE.md](OUTLINE.md): the living plan, with milestones, region sizes, gate karma, the playtest checklist, and what is built and tested
- [Game plan](Downstream%20a%20Rain%20World%20successor%20game%20plan.md): the original design
- [AUDIT.md](AUDIT.md): our code checked against the game's, on December 24
- [docs/region-map.svg](docs/region-map.svg): the draft map of every region

`CLAUDE.md` holds the short rules. To write this file again at the end of a session, the user types `/handoff`.

## What we were doing

**Getting the mod ready for its first Steam Workshop upload.** On December 26 the user asked whether it was fine to upload yet, and had these done first:

- **The live coils were redrawn,** because the user thought electric parts looked odd "just being on regular bricks". Six rooms and three of the Heir's fallen versions use the game's own coil pieces now, with hubs at the ends and machinery behind: `DEWL_C03`, `C04`, `C05` and `E03`, `DSPR_E03` and `E06`, and the fallen `DEWL_C03`, `DEWL_C05` and `DSPR_E06`. The aim was to keep them as hard as before.
- **The id is `melons.downstream` and the author is Melons.** They were `ryan.downstream` and Ryan.
- **The Workshop picture and description are in,** as `mod/thumbnail.png` and `description` in `mod/modinfo.json`.
- **20 leftover files were moved out of the installed mod** to the Recycle Bin, so they won't be uploaded.
- **The zoomable map went online** at meloons.xyz/downstream.

**Where it stopped:** the mod was ready, and the user had turned it on again under its new id. The game was open on this PC when these notes were written. **Nobody has said whether the upload happened, so ask.**

| | State on December 26, 2026 |
| --- | --- |
| Version | 0.12.0. The number hasn't changed since December 24, though much has been added |
| Built and installed | Yes. The installed mod matched `mod/` file by file |
| Committed and pushed | All of the mod, up to `3a02a43ad`. The commit with these notes came after that, and wasn't pushed when it was made |
| Tests outside the game | All 16 pass |
| In the real game, by script | Every room loads with its creature routes. The new coil rooms were photographed, and the campaign menu and one room were tried with the new id |
| Played by a person | Sessions 1 to 6 of the checklist, on December 23 and 24. **Nobody has played sessions 7 to 18** |

**What there is to play:** all eight regions, 246 rooms in all with the shelters, plus 13 gates. The Forebear climbs either tower and lights its lamp. The Heir starts there and goes all the way down to his ending. 55 rooms have a fallen version for the Heir.

## What's unfinished

1. **Ask whether the mod was uploaded to the Workshop.** The game does it from its Remix menu, and makes a first upload unlisted. Claude advised keeping it that way until the coil rooms and more of sessions 7 to 17 have been played. The user hasn't said when it should be public. Once it is up, change the line in `README.md` that says it isn't on the Workshop.
2. **Play sessions 7 to 18 in `OUTLINE.md`.** Only a person can. Start with session 18, which has the new coil rooms and the repairs nobody has seen working, then session 7. On another PC, pull and install first.
3. **Final art and palettes for each region, in both eras.** Milestone 12, not started as a pass of its own.
4. **The final balance pass,** once people have played. Creatures move about far more than they did when sessions 1 to 6 were played.

**Questions the user hasn't answered:**

- Should the Workshop description say that Downpour or The Watcher is "recommended"? It says optional now. Without either, the Heir gets rain instead of cold, and has no rimecoats, strawberry lizards or shaggy fur.
- Should the Gutterlands, the Sluiceworks and the Rootdeep have fallen rooms for the Heir too?
- Is it right that lighting the lamp locks in what the Forebear did that cycle, though he hasn't slept?
- Should cling resin last in a stash, as ropes and sail seeds do? `Stashes.Lasts` leaves it out, perhaps by mistake.
- Should one spear thrown several times leave the Heir several poles? It can now.
- The East Wall and the Twin Spires follow the West Wall's rules: few shelters, no floors in the open, and a harder way inside. Nobody asked for that there by name.

**Left uncommitted on purpose:**

- `map/`, `region-maps/`, `tools/region-maps/`, `tools/map/build_map.py` and `tools/map/viewer.html` belong to another Claude session, "Map generation for rw-mod". They are finished, with the new coil rooms in them, and it is waiting for the user to tell it to commit. Don't add them to other commits. `map/` alone is over 44,000 changed files.
- `Downstream playtest checklist.xlsx` and `Downstream room checklist (filled in).xlsx` are the user's own files. The first only has sessions 1 to 6, and all of its results still say "To do", so go by `OUTLINE.md`. The second says what was wrong with each room on December 25 and what was done.

## Known bugs

- **The Heir could get stuck above his gate at the foot of either wall. Not seen, only possible.** `GATE_DMID_DWWL` in the west and `GATE_DSLU_DEWL` in the east cost him 3 karma, and he starts at 1, so he needs two good sleeps in a row at 3 food each. The west Heir got through on December 24 without commands, and the east Heir finished as well, but that was with the old stand-in towers and before much of either wall was built. Checks 77 and 88 are for this. If he can get stuck, that is a bug, but ask before making the gate cheaper.
- **Resin lying in grass in a dark room is only partly visible.** `look@ROOM` in the playtest shows it.
- **The map tool can write to a save if Downpour is off.** `tools/map/exporter/MapExporter.cs` doesn't block the way the game saves on a quit. It is in `AUDIT.md`, and was left because the other session was working on that tool.
- **If SlugBase can't read our part of a save, an empty record is saved over it.** Rare, and left as it is, because there is nothing better to go on with.
- **Menus and maps outside a save treat every Heir as the west one.** It has no effect today, because none of our files there differ.
- **Co-op is untested.** Whether each Heir has his own speed with Jolly Co-op, and how slugpups behave, is unknown.
- **On a phone, the panel covers much of the online map.**

**Fixed, but nobody has seen the fix work in the game:** the ending without Downpour, the key staying the same after a death before the first sleep, newcomers in dens the Forebear emptied, gate costs on the Heir's map, and the rimecoat's voice and staying out late. Checks 193 to 197 are for these.

**Difficulty tested before 0.10.0 doesn't count.** Until then, rain couldn't kill anyone in the open.

## Decisions and why

### The user's

**Working together**

- **Install, commit and push only when asked.** Work goes straight to `main`. No session links in commits.
- **Never soften the difficulty.**
- **When a room fix is asked for, apply it everywhere the same thing happens,** and add it to `check_rooms.py` if it can be checked.
- The user often follows from another device, so send pictures as files and put questions in the message itself.

**The Workshop and the web**

- **The id is `melons.downstream`. Never change it after the first upload:** the game finds the Workshop item and the list of enabled mods by it, so a new id would make a second item.
- **An early upload is fine.** This replaces the older rule that nothing goes up until every milestone is done.
- **The zoomable map is public,** in the `downstream` folder of the user's `meloons.xyz` repository, which Vercel publishes.

**Rooms**

- **Rooms are a whole number of screens,** because the user wants every change of screen to feel like the game's: 68, 119, 170, 221 or 272 tiles wide, and 38 tiles a screen upwards. The 17 rooms that are 204 wide have steps of 89%, which the user is fine with.
- **Each screen is framed around its middle,** except on the outside climbs of the walls, "since the view is part of the region".
- **Few shelters:** three on the West Wall instead of five, because the game's own Wall has two.
- **On the West Wall the outside is the main way, for the view, and the inside is harder.** Open rooms there have no floor, so a fall kills, as in the game.
- **Tight passages that loop back,** not caves with floating ledges or a line of boxes. Compare new rooms with the game's own. No two climbs should use the same shapes.
- **Exits open within 3 tiles of the edge of the screen, and nobody falls further than they can see.** Never fix that with a plank floor across the join.
- **Every climb can be done with ropes alone or with a sail alone.** This is about the shape of the rooms, not how much gear lies in them. `DSPR_E02` takes four ropes and has two, and the user is fine with it, because one sail does the whole climb.
- **One long blend of colours for the Forebear,** from the brown of Garbage Wastes to the dusty colours of the walls, instead of a palette for each part.
- **The Rootdeep is less than half as bright as it was.**
- **Hidden tunnels stay hidden,** and the cables in front of rooms and the random plants stay as they are. The flooded tunnel in `DGUT_A05` is meant to be there.
- **Region names wait only where it adds to the reveal.** Shelters and gates have none.
- **The orb, `DWWL_C06`, hangs high and can't be reached from the ground.** For the Heir it has swung down on its arm, the way the user drew it: both bars of the arm on the orb, the top one torn off the wall, and half of the strut jammed against the wall. The jammed half has to touch the wall.
- **More of the Canopy has collapsed than was first planned,** and three rooms there have long jumps for a well-fed Heir. They only ever save time, because a hungry Heir must never be stuck.

**Story and looks**

- **The Forebear's story ends when he lights the lamp.** If he lights both, the last one counts.
- **The Forebear is slate blue,** because light blue stood out too much. He has a scarf of old rope, dark hands and a tail that darkens. The Heir has the same tail, and the Saint's fur.
- **The story pictures follow the style of the game's own intro and ending,** with the proportions of the menu art, thick arms that don't reach too far, and **a different expression in every picture.** The old wall painting in the Heir's opening keeps its design, flakes and all.
- **The Heir's credits open on "Rain World Downstream".** All other credits are left alone.
- **The songs are approved,** on December 26. All of them are the game's own.

### Claude's, or with nobody recorded as deciding

- **None of the game's art goes in the mod.** The user was promised this. The ascended Heir on the menu is the Monk's picture, recoloured while the game runs.
- **Downpour isn't required,** because that would shut out players with only the base game or The Watcher.
- **Coils let into a wall have no hub,** because it would block a tunnel or a climb. They are set in metal instead.
- **Any two regions share one connection at most,** and sit where the region map puts them: the Middens and the West Wall to the west, the Sluiceworks and the East Wall to the east.
- **The gates into the Twin Spires cost the Heir 1 both ways,** so his first gate can't trap him.
- **Danger music is borrowed from the game,** a different bank for each region, the same in both eras. Each kind of place keeps one background sound in both eras, so that the Heir recognises it. Every bank that suits is used up.
- **Gear is explained by meeting it somewhere safe first,** not with text. Resin only lies on solid ground, because it falls through catwalks when bumped.
- **The Heir ignores Downpour's "unlock all campaigns" setting.**
- **Dens are at least 8 tiles from any way in,** and in the same place in both versions of a room.
- **The web map is a lighter copy,** about 200 MB instead of over 1 GB, because the full one is too much for a free host.

## What didn't work

**Rooms**

- **Plank floors to stop blind falls.** They looked unnatural and blocked a drop people wanted to take. Reshape the rock instead.
- **The same floating slab for every step of a climb,** and **copying Garbage Wastes closely.** Both were noticed and rejected.
- **A second screen only two thirds of a step on.** 98 rooms were cut from 136 tiles wide to 119, and `DEWL_C06` was widened to 170.
- **A floor level with the join between two screens.** The player stands half under the picture. Feet at 35 or lower, or 39 or higher, are fine.
- **Water with its surface on a join.** Swimming flipped the picture back and forth in the first `DEWL_D04`.
- **Coils on plain brick,** and then the first redraw of them, which had pale triangles at buried hub corners and dark coils in floors. The "coil" fit in `tools/rained/build_levels.lua` and lights in `Lighting.cs` fixed those.
- **Cuts through a hub or a wheel.** They left fragments in `DSPR_E06`, so its columns are listed one by one in `Framing.cs`.
- **Pieces hanging in the air, matching rows, and two rooms alike.** Ten Canopy rooms and three spire rooms were drawn twice for that. Look for it before showing anyone.
- **Two updrafts that touch.** They make one free ride up the wall.
- **Steps two tiles high near dens.** Creatures can't get over them, so use one-tile steps or slopes.
- **Rained's "Dirt" material** leaves white specks.
- **The game's Darkness effect in the last shaft, `DROT_E01`.** It did nothing there, so the shaft fades to a dark palette instead (`Dusk` in `Rootdeep.cs`).

**Characters and pictures**

- **A crossed harness on the Forebear** looked like a letter A, and dark feet looked like trousers.
- **The first story pictures** had thin bodies, thin arms, very long tails and one expression throughout. All 19 were painted again.
- **The mark in its usual pale colour on the Heir's menu picture.** It couldn't be seen on his sky, so it is rust.

**Creatures**

- **Letting the game pick where the rimecoat hides.** It keeps choosing again, and the lizard never settles. `RimecoatAmbush.FindSpot` picks instead, and `Creeping()` allows for the moments when the game drops out of a crawl.
- **Letting the sailback collide with people.** It knocked away anyone trying to land on it.
- **Going by the linewalker's body for where it stands.** It got stuck at the foot of poles, so it remembers the tile its feet are on (`standing`).

**Tools**

- **Installing while rooms are still being drawn.** The pictures and the walls then don't match.
- **Paths that start with `/` in Git Bash,** such as `git sparse-checkout set '/downstream/'`. It turns them into Windows paths, so nothing matches. Run `export MSYS_NO_PATHCONV=1` first.
- **Background sounds at the same volume.** The recordings differ by over 25 dB, so thunder, howling wind and caves are turned down.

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

   If Steam's library isn't in `C:\Program Files (x86)\Steam`, add its location. On the main PC it is `D:\Steam\steamapps`:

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

When you stop, run `/handoff` in Claude Code, which updates the notes and commits them, or commit by hand. Then push:

```powershell
git add <the files you changed>
git commit -m "What changed"
git push
```

Don't use `git add -A` on the main PC, because it would also add the map files and spreadsheets listed under "What's unfinished".

Then build and install again on the PC you moved to, because the built mod isn't in the repository.

### Rained, for changing rooms

Version 2.5.1 was used, in `D:\Downloads\rained_v2.5.1_win-x64` on the main PC, with its tile data downloaded from inside the app, about 4.7 GB in all. Either set it up again or copy the whole folder across. If you copy it, open it once and check the data folder in its settings, because it remembers the old PC's full path.

### The decompiled game

It is only for reference. On the current PC it is in `C:\Users\ryanp\Documents\CS\Claude\rw-decompiled`, next to this project, and matches the installed game, v1.11.8. To make one, install `ilspycmd` (some versions install it as `ilspycmd.cmd`) and run it on `RainWorld_Data\Managed\Assembly-CSharp.dll` in the game's folder. Keep the result out of this repository, because it is the game's code.

## Everyday commands

Run these from the project folder. On the main PC, add `-p:SteamApps="D:\Steam\steamapps"` to every `dotnet build`, use `D:/Steam/steamapps` as the steamapps folder, and set `$env:STEAMAPPS` to it for the tests.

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

- `src/`: the mod. `History/` records what the Forebear leaves behind, `Gear/` is ropes, sail seeds, updrafts, cling resin and drift cells, `Creatures/` is the rimecoat, the linewalker, the sailback and letting Miros birds into the Middens, `Towers/` is the lamp and where the Heir starts, `Gate/` is the key, the deep gate, the ending and the Heir's gate costs, `Sluice/` is the great sluice, the water it changes and the creatures' routes for each level, `Screens/` is when the camera moves to the next screen, where the cycle timer is empty, the songs as a region's name appears and the credits title, `Story/` queues the painted scenes, `Forebear/`, `Heir/` and `Looks/` are how the two look and move, and Still Water far off, `CampaignMenu/` is their pages in the menu, `Futures/` is the Heir's weather, the broken gates and what became of the scavengers, and `Eras/` picks which version of the world each save uses.
- `mod/`: what gets installed. Everything under `mod/world` and `mod/modify` is generated, by RoomBuilder or `tools/bake_rooms.py`, except `world_su.txt` and the two `su_c04_settings` files, so change the generator and not the files.
- `tools/RoomBuilder/`: `Gutterlands.cs` and `Middens.cs` with the four files beside each, `CableCanopy.cs`, `TwinSpires.cs`, `Rootdeep.cs`, `Sluiceworks.cs`, `EastWall.cs`, `WestWall.cs` and `Slice.cs` hold the room layouts and creatures, `Parts.cs` the pieces they share, `Journey.cs` how far along each room's colours are, `Scenery.cs` the materials and plants, and `Lighting.cs` the sunlight.

A Forebear's history goes through three stages: **recording** in his own save, so dying undoes it, **locked** in the save slot when he lights the lamp, and **inherited** when an Heir's campaign starts. An Heir never sees a newer history until his campaign is restarted.

### Rooms

- **`Slice.cs` puts every region together,** and gives a fallen room the look and the `Cuts` of the one it replaces. Fallen rooms are called `<room>down` and are built by the same method with `down` set, so a change to one usually changes both. `C06Fallen` is the exception, in both walls. `DMID_H02EAST` and `DMID_H07EAST` are for the east Heir only.
- **The code for a room that was 136 wide still draws it 136 wide.** `Cuts` in `tools/RoomBuilder/Framing.cs` lists which columns come out, and `Layout.Cut` takes them out afterwards. Take positions from the finished room file, not from the code, and look at `Cuts` again after changing the shape.
- **Coils:** `Layout.Coil` makes one, three tiles thick and an even number long, and `Layout.Hub` the five-tile hub that holds an end of it. A hub stands one tile proud and is safe to touch. Only the top and bottom of a wide coil kill, or the sides of a tall one, and `check_rooms.py` won't count those as footing. Keep them at least 8 tiles from any pipe.
- **`Falls` in a layout is running water,** `Distant` is what can be seen far off, and `Cable` tiles are drawn as bundled pipes. `Hatch` in `Parts.cs` puts a pipe in a floor. `TippedDish` draws a dish at an angle with a clean edge, where `Tip` leaves ragged ones.
- **A pipe comes out the way it went in.** `check_rooms.py` checks it, except at gates and shelters.
- **`check_rooms.py` allows for 6 tiles across,** so a wider gap never counts as a way through. `climbs` in it allows ropes and sails together, so to test one alone, leave the other out. A rope only bites within 38 tiles.
- **`DEWL_A02DOWN` is in `LATER_GEAR`** there, because neither version can be climbed on foot.
- **Loose rocks and spears** are scattered by the game. `Loose` in `RoomFile.cs` thins them out in rooms with a lot of flat floor.
- **Poles are always solid.** `Scenery.cs` keeps wear off them, and `tools/weather_poles.py` adds the small bumps the user asked for. `build_rooms.sh` runs it by itself.
- **Clouds** are set by `CloudsFrom` and `CloudsTo` in `WestWall.cs`. **The Rootdeep's darkness** is `Dark` in `Rootdeep.cs`. The effect leaves water alone, so the region has its own palettes, and rooms with the VoidMelt shimmer ignore it.
- **The scavengers' graffiti** is the user's own drawing, in `art/scavenger-graffiti`. `python tools/make_graffiti.py` makes the small ones in `mod/decals`, and `Settlement.cs` puts them up.

### Creatures

- **World files can't name a new creature,** so `Futures/Newcomers.cs` puts them in their rooms.
- **The linewalker** borrows the blue lizard's routes. Never give it a room that needs ropes to get through. `Catch` sets `dangerGrasp` by hand, or he couldn't stab free.
- **The sailback** has none of the game's own thinking or paths. `Airways.cs` reads a room once for its updrafts and ledges. Its back is one of the game's climbable vines, but the jump off is ours (`Launch`). A new home needs a den, updrafts and ledges beside them.
- **Miros birds** need `Room_Attr` lines with Remix or The Watcher on, from `Attractions` in `Middens.cs`, and a fixed list without them, which `Creatures/MirosTunnels.cs` adds ours to. They also need a side opening at least 5 tiles high.

### Looks, scenes and menus

- **The Forebear waiting in the last room is drawn by `Ending.cs`,** so any new look for him has to be added there as well as in `ForebearScarf.cs` or `DarkTail.cs`.
- **Story scenes:** `tools/story_art` paints them. Edit the scene, paint it with `python tools/story_art/heir.py PAINTED` (or `forebear.py`, `lamp.py`, `ending.py`), then export it with `python tools/story_art/scene.py PAINTED heir`. `cats.py` has both slugcats, with their expressions in `EYES`. Darkened corners go in a layer called "shade", because `StoryScenes.cs` makes every "glow" layer flicker. SlugBase plays the openings by itself, and `Beacon.cs` and `Ending.cs` ask for the others through `StoryScenes.Next`.
- **`python tools/story_art/workshop.py PAINTED`** paints the Workshop picture, which has to be under 1 MB, and `workshop.py credits` the word in the credits.
- **Menu pictures** come from the user's originals in `tools/menu-art`, cut into layers by `python tools/menu_art.py`. A new picture needs the outlines in that script drawn again. The sleep and death screens still use the game's own.
- **`description` in `mod/modinfo.json`** is what the game sends to Steam, with `<LINE>` for a new line.
- **The online map:** `python tools/map/web_copy.py <folder>` makes the light copy from `map/`. Put it in the `downstream` folder of the `meloons.xyz` repository and push that. It doesn't update by itself, and stops with a message if the page in `map/` has changed too much.

## Things that cost time to find out

- **After an install, the game stops at a box asking to reapply the mods** the next time it starts, and waits for a click. In-game tests hung there until the script learned to skip it. If you see it yourself, press OK.
- **Draw rooms in one Rained run at a time.** Each takes about 10 GB of memory, and two at once nearly used up 32 GB.
- **PowerShell ignores case in variable names,** so `$K` and `$k` are the same. This broke several tests.
- **`check_rooms.py` should only complain about rooms that are "not rendered".** `su_walltest` never was, and nor is any room that isn't in the work folder you give it. Anything else is a real problem.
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
- **After the mod's id changes, the game turns it off once,** because its list of enabled mods goes by the id. Turn it on again in the Remix menu. The playtest counts it as on, whatever that list says.
- **Installing only copies,** so files removed from `mod/` stay in the installed mod and would be uploaded with it. Compare the two folders before an upload.
- **In the playtest, players start at tile (15, 25),** which is open sky in rooms such as `DCAN_B02`. If a test makes no sense, check that he is alive. In `screens@` a creature can kill him, and the rest of that run is skipped: look for `LOST`.
- **`build_rooms.sh` can stop at once with "a user-mapped section open".** Another program had a room file open. Nothing is drawn, so run it again.
