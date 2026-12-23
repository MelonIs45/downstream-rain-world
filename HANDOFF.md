# Handoff

Written on December 23, 2026, for picking Downstream up on another PC. It covers setup, where things stand, and what isn't obvious from the code.

- [Game plan](Downstream%20a%20Rain%20World%20successor%20game%20plan.md): the original design
- [OUTLINE.md](OUTLINE.md): the living plan, with milestones, region sizes, gate karma, and what is built and tested
- [docs/region-map.svg](docs/region-map.svg): the draft map of every region

If you use Claude on the new PC, open it in this folder and ask it to read this file and `OUTLINE.md` first. It won't remember any earlier conversations.

## Where things stand

- **Version 0.12.0 is built, but nobody has played it, or anything since 0.6.0.** 0.5.1 was played on December 23, 2026, and 0.5.2 answered what came out of that. In 0.5.0 the Forebear reached the tower, and the lamp saved his history with no errors.
- **Playable:** 19 Gutterlands rooms, 15 in the Middens, 7 in the Rootdeep, 9 in the Sluiceworks, five karma gates, 4 West Wall rooms and 8 East Wall rooms, each wall ending in a stand-in tower. The Forebear climbs either one, and the Heir starts at the top of the same one. He can go all the way down to an ending.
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

### Next

1. Install 0.12.0 and restart both campaigns. The rooms have changed shape, so his old spears and ropes may be in odd places.
2. Play it and check whether any room is too dark to read, then go through the test lists under milestones 6 to 12.
3. Carry on with milestones 6 to 9: the West Wall, and the rest of the Middens, the Rootdeep, the Sluiceworks and the East Wall. The other 31 or so Gutterlands rooms (milestone 5b) are still to do.
4. Milestones 3, 4 and 5 in the outline have test lists with boxes still to tick.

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

It is only for reference. To make one, install `ilspycmd` (some versions install it as `ilspycmd.cmd`) and run it on `RainWorld_Data\Managed\Assembly-CSharp.dll` in the game's folder. Keep the result out of this repository, because it is the game's code.

## Everyday commands

Run these from the project folder.

| To do this | Run this |
| --- | --- |
| Build and install the mod | `dotnet build src/Downstream.csproj -t:Install` |
| Test the mod outside the game | `powershell -ExecutionPolicy Bypass -File tools\tests\run_all.ps1` |
| Try new gear and creatures in the real game, with saving blocked (about a minute a scene) | `python tools/playtest/run.py <steamapps folder> <output folder> forebear heir`. The top of that file says how to build it first |
| Redraw every room (about 5 minutes) | `bash tools/build_rooms.sh <Rained folder> <work folder>` |
| Redraw some rooms | the same, followed by room names such as `dgut_a01 dgut_b02` |
| Check every room | `python tools/check_rooms.py <work folder>`, then a region such as `dmid` to check only that |
| Redraw the region map | `python tools/region_map.py` |
| Make the zoomable map of every room, with the game closed (about 2 minutes) | `python tools/map/build_map.py <steamapps folder>`, then open `map/index.html`. The result is in the repository, so commit it only now and then: each new version can add up to 250 MB |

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
- `downstream_give rope` (or `sail`, `resin`): drops climbing gear
- `downstream_wall`: goes to the old test wall. Only works in Outskirts

## How it fits together

- `src/`: the mod. `History/` records what the Forebear leaves behind, `Gear/` is ropes, sail seeds, updrafts and cling resin, `Creatures/` is the rimecoat, `Towers/` is the lamp and where the Heir starts, `Gate/` is the key, the deep gate, the ending and the Heir's gate costs, `Sluice/` is the great sluice and the water it changes, `Futures/` is the Heir's weather, the broken gates and what became of the scavengers, and `Eras/` picks which version of the world each save uses.
- `mod/`: what gets installed. Everything under `mod/world` and `mod/modify` is generated, except `world_su.txt` and the two `su_c04_settings` files, so change the generator and not the files.
- `tools/RoomBuilder/`: `Gutterlands.cs`, `Middens.cs`, `Rootdeep.cs`, `Sluiceworks.cs`, `EastWall.cs` and `Slice.cs` hold the room layouts and creatures, `Parts.cs` the pieces they share, `Journey.cs` how far along each room's colours are, `Scenery.cs` the materials and plants, and `Lighting.cs` the sunlight.

A Forebear's history goes through three stages: **recording** in his own save, so dying undoes it, **locked** in the save slot when he lights the lamp, and **inherited** when an Heir's campaign starts. An Heir never sees a newer history until his campaign is restarted.

## Decisions already made

- Nothing goes on the Steam Workshop until every milestone is done.
- Any two regions share one connection at most.
- Regions sit where the region map puts them: the Middens and the West Wall to the west of the start, the Sluiceworks and the East Wall to the east. The way on leads that way too.
- Regions should feel organic and loop back on themselves, not run in a line or look like boxes.
- The Gutterlands start out like Garbage Wastes, but aren't a copy of it. The dump, the drains, the rooftops and the works near the gate are each built of different things.
- Colours are one long blend for the Forebear, from the brown of Garbage Wastes to the dusty colours of whichever wall is nearer. Parts of a region don't get palettes of their own.
- The Middens are open and rolling above ground, with scaffolding, and crooked burrows below. Every camp can be gone around.
- Rooms are built from passages, with rock to go round, a second way through and pockets to find. How tight they are varies: a few are big and open, some are nearly all crawlways.
- Exits open within 3 tiles of the edge of the screen, and nobody falls further than they can see. `check_rooms.py` checks both everywhere but the wall.
- A shelter's door faces the way you arrive. The room tool turns it by itself, and `check_rooms.py` checks it.
- Gear is explained by meeting it somewhere safe first, not with text.
- The Heir ignores Downpour's "unlock all campaigns" setting on purpose.
- Both towers are stand-ins until the real ones are built. If the Forebear lights both lamps, the last one counts.

## Things that cost time to find out

- **Close the game before installing,** or it keeps the mod's file locked.
- **Version numbers** are in both `src/Plugin.cs` and `mod/modinfo.json`. Change them together. A new version is also what makes the game merge the region files again.
- **SlugBase matches save keys by how they start,** so no key may begin with another. A test checks this.
- **Rained reports success even when it fails.** `build_rooms.sh` looks for the results instead. A crash message at the very end of its log is harmless if the line above says `0 failed`.
- **Rained's `placeTile` doesn't work from the command line,** so `build_levels.lua` fills in tiles itself. Its scripts can't set the light either, so the script swaps in a painted light map. Without one, every surface is evenly lit.
- **Rain only kills above a strength of 0.5.** `check_rooms.py` checks that every room is over it.
- **The game's cold works in any room whose danger type is `Blizzard`,** not only in Saint's campaign. It needs Downpour or The Watcher.
- **New players appear at tile (15, 25)** of the starting room, so it has to be open there.
- **Scavengers and lizards mostly don't jump.** Poles have to touch the ledges they lead to, or creatures get stuck in their dens.
- **The Middens and the West Wall are written back to front.** Their code runs from left to right, and `Slice.cs` swaps left and right for the whole region, so "right" there is west in the game. Gates are already the right way round.
- **A gate whose first-named region is on the right needs `SWAPMAPSYMBOL`** in `locks.txt`, or the in-game map shows the wrong side's karma. `check_rooms.py` checks this.
- **Gates and shelters need exact shapes,** because the game draws their doors at fixed places. The numbers in `Slice.cs` match the game's own rooms.
