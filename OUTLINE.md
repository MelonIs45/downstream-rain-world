# Downstream: mod outline

This turns [the game plan](<Downstream a Rain World successor game plan.md>) into something to build from. The plan stays the source for story, regions and creatures. This file covers how each part gets made, in what order, and where the plan needs a decision.

Facts about the game come from your decompiled copy and your installed game, both v1.11.8. Code references are to files in that copy. `HANDOFF.md` says where it is.

**What a ticked box means:** under a milestone's own list, that it is built. Under "To test" and in the playtest checklist, that a person has played it and it passed. You played sessions 1 to 6 on December 23 and 24, 2026, and all of it passed but the error log, number 23. They cover milestones 1 to 5, and the parts of 6 to 12 that existed then. **Everything built since has been tried in the real game by scripts and passes the tests outside it, but nobody has played it through.** You looked at some of the new rooms on December 25, and what you found was fixed. Sessions 7 to 18 are for the rest.

## In short

- **What it is:** a region and campaign mod with two new slugcats, where the second one's world is built from what the first one did.
- **Riskiest idea, now less risky:** passing the Forebear's history to the Heir. The game has a save area that outlives any single campaign, and SlugBase can write to it.
- **Biggest danger:** size. The original Wall is about 25 screens tall, so each doubled wall is about 50, and there are two of them in two eras.
- **First goal:** one spear, stuck in a wall by the Forebear and found by the Heir. Everything else depends on that feeling good.

## Decisions for you

Each has a default, and the rest of this outline assumes it.

| # | Question | Default |
| --- | --- | --- |
| 1 | The plan gives each new Forebear run "its own slot". The game keeps one save per slugcat in each of its save slots. What happens to the old history? | Each save slot holds one finished history. The Heir copies it when he starts, so a later Forebear run can't change his world partway down. |
| 2 | What happens when the Heir starves? In Rain World a starving slugcat must fill his whole meter to recover, and a full meter is also the Heir's top speed. | While starving, he goes from 0.875× empty to 1.27× full. Those are the game's own starving speeds for Survivor and Rivulet. |
| 3 | Can lizards climb the Forebear's old ropes? The game's rope climbing works for players, but lizards don't use it. | Slugcats only at first. Add lizards later if it still seems worth custom AI work. |
| 4 | Are the iterator interiors in the first full version? | No. Take the plan's first cut now: climb outside, with a chamber at the top. Add interiors later. |

## How each system works

### 1. History (build this first)

Three stages, so that dying, starving or quitting can't record something that didn't happen:

1. **Record.** During the Forebear's run, changes are stored in his own save (`MiscWorldSaveData`) and roll back with it.
2. **Lock.** When he reaches a tower, the record is copied to the slot-wide data (`MiscProgressionData`). Deleting a campaign doesn't clear that area.
3. **Inherit.** When the Heir's save is created, it takes its own copy.

SlugBase offers `GetSlugBaseData()` with `TryGet` and `Set` on both areas.

| Recorded | Contents | Limit |
| --- | --- | --- |
| Tower | West or east | 1 |
| Key | Five symbols, each 0–5 | 1 |
| Spears and ropes | Room name, tile, direction, type | Last 30 per wall |
| Stashes | Shelter name and items, without food | 1 per shelter, 12 items |
| Lizards | Kills per den, and lizards tamed (not built yet) | Counts only |
| Scavengers | Reputation, kills, trades | Counts only |
| Sluice | Open or shut | 1 |

- **Spears need their own record.** The game keeps a wall spear for only 3–6 cycles (`Spear.cs:344`), so early ones would vanish before the tower. Record a spear when it sticks, and remove the record if the player pulls it out.
- **Old spears should be a new object,** a rusted pole that adds climbing tiles the way `Spear.cs:433` does but can't be picked up.
- **Save room names, not room numbers.** Numbers can shift when the map changes.
- **Include a version number** in the record, so an update doesn't break existing saves.

### 2. Eras and the two futures

Use three timelines: `Forebear`, `HeirWest` and `HeirEast`. Each room can then have its own settings file per timeline, and world files can change connections and creatures the same way.

The Heir's timeline is chosen from the locked tower when his save is created (`SaveState.currentTimelinePosition`). SlugBase normally assigns one timeline per character, so this needs a hook.

Handle the sluice, scavenger town and lizard changes in code. As timelines, they would multiply the number of files.

### 3. The Heir's speed

- Set `runspeedFac`, `poleClimbSpeedFac` and `corridorClimbSpeedFac` whenever food changes, on a straight line from 1.0 to 1.75, 1.8 and 1.6. The plan's top figures match Rivulet's exactly.
- Count quarter pips too, so speed and colour change smoothly.
- Update `initRunSpeedFac` as well. One of the game's levitation routines resets run speed to it (`Player.cs:13993`).
- Blend fur from rust to amber using the same value.

### 4. The key and the deep gate

- Create the pattern with the Forebear's save and lock it with his history.
- The game already has karma symbol art to reuse.
- The deep gate is a custom door inside the Rootdeep, not a karma gate between regions. The plan's map has three ways into the Rootdeep, and this way all three meet at one door. For the Forebear it never opens.
- Three wrong tries flood the chamber until the next cycle.
- The spire wall shows all five symbols. The three weathered copies show two or three each, and together must cover all five.

### 5. Weather

- **Cold:** the game's blizzard and body-cold systems can be set per room. The world-wide blizzard behaviour is tied to Saint's timeline (`RainCycle.cs:59`), so the Heir's cold regions need a hook.
- **Clouds:** the height where clouds start and end is a per-region setting (`cloudsStart`, `cloudsEnd`), which suits taller walls.
- **Needs an expansion:** cold works with either Downpour or The Watcher.

### 6. Climbing gear

| Item | Starting point | Difficulty |
| --- | --- | --- |
| Spear | Already in the game | None |
| Grapple worm | Already in the game (`TubeWorm`) | None |
| Tether spool | New rope object using `IClimbableVine`, which players can already climb | Medium |
| Sail seed | New item: slower falling, lift in updraft zones | Medium |
| Cling resin | New wall-grip state for the player | Hard |
| Drift cell | New item: low gravity, recharges in Crown rooms | Medium |

Build the tether spool and sail seed first. They are the core of climbing up and gliding down.

### 7. Creatures

- **Returning:** placed through world files, per timeline. The code registers strawberry lizards and miros vultures with *either* Downpour or The Watcher, so the plan's "players would need Downpour" may be too strict. Test with each expansion alone.
- **New, in order:** Rimecoat (closest to existing ambush lizards), Sailback (simple path, but riding it is new), then Linewalker (needs ropes working first).

## Regions

These codes don't clash with the game or your installed mods.

| Code | Region | First needed |
| --- | --- | --- |
| `DGUT` | Gutterlands | Milestone 5, 5b (the rest) |
| `DWWL` | West Wall | Milestone 4 (test rooms), 5 (Skirt), 6 (the rest) |
| `DROT` | The Rootdeep | Milestone 7 (built) |
| `DMID` | The Middens | Milestone 6 |
| `DCAN` | Cable Canopy | Milestone 9 |
| `DEWL` | East Wall | Milestone 9 |
| `DSPR` | Twin Spires | Milestone 6 (west), 9 (east) |
| `DSLU` | Sluiceworks | Milestone 8 (built) |
| `DSTW` | Still Water, inside | After the first full version |
| `DLAN` | Lantern, inside | After the first full version |

### Draft map

[docs/region-map.svg](docs/region-map.svg) shows how the regions connect. Any two regions share one connection at most. The Middens to Cable Canopy link was added after the first plan, to give the west side a second way up. Redraw it with `python tools/region_map.py`.

### Region sizes

Each new region is sized against one from the base game. A screen is one camera view, which is the better measure of how much there is to draw and explore. Existing sizes were counted from the installed game's files. They include shelters but not gates.

| New region | Compared with | That region has | Target | Shelters |
| --- | --- | --- | --- | --- |
| Gutterlands | Same as Outskirts | 51 rooms, 71 screens | 50 rooms, 75 screens | 4 |
| Sluiceworks | Same as Drainage System | 42 rooms, 67 screens | 40 rooms, 65 screens | 4 |
| The Middens | Same as Garbage Wastes | 49 rooms, 95 screens | 50 rooms, 99 screens | 6 |
| Cable Canopy | About ¾ of Chimney Canopy | 34 rooms, 76 screens | 25 rooms, 57 screens | 3 |
| West Wall | Twice The Wall, plus shelters and side rooms | 8 rooms, 32 screens | 22 rooms, 71 screens | 3 |
| East Wall | Twice The Wall, plus shelters and side rooms | 8 rooms, 32 screens | 21 rooms, 61 screens | 3 |
| Twin Spires, both together | About half of Sky Islands | 36 rooms, 78 screens | 18 rooms, 42 screens | 2 |
| The Rootdeep | About a third of Subterranean | 56 rooms, 209 screens | 20 rooms, 70 screens | 2 |
| **First full version** | **About 40% of the base game** | **596 rooms, 1,418 screens** | **246 rooms, 542 screens** | **27** |
| Still Water, inside (later) | About half of Five Pebbles | 67 rooms, 187 screens | 35 rooms, 95 screens | 2 |
| Lantern, inside (later) | About half of Five Pebbles | 67 rooms, 187 screens | 35 rooms, 95 screens | 2 |

The Wall here means only the climb itself, which is one part of The Exterior (46 rooms, 138 screens in all).

These totals count each room once. The Heir's era reuses the layouts, but every room still needs a second pass for water, ice, creatures and changed connections.

For reference, the other base regions are Industrial Complex (46 rooms, 77 screens), Shaded Citadel (68 and 144), Shoreline (55 and 148) and Farm Arrays (46 and 128).

### Gate karma

Karma runs from 1 to 5 here, because neither slugcat can go above 5 without something that raises the cap. The base game's gates also run from 1 to 5 and average about 2.6.

| Gate | Forebear, going up | Forebear, going back | Heir, going down | Heir, going back up |
| --- | --- | --- | --- | --- |
| Gutterlands – Middens | 2 | 1 | 2 | 1 |
| Gutterlands – Sluiceworks | 3 | 1 | 2 | 1 |
| Gutterlands – Cable Canopy | 5 | 2 | 4 | 1 |
| Middens – Cable Canopy | 5 | 2 | 4 | 1 |
| Middens – West Wall | 3 | 2 | 3 | 1 |
| Sluiceworks – East Wall | 3 | 2 | 3 | 1 |
| West Wall – Cable Canopy | 3 | 3 | 2 | 2 |
| East Wall – Cable Canopy | 3 | 3 | 2 | 2 |
| West Wall – Twin Spires | 4 | 1 | 1 | 1 |
| East Wall – Twin Spires | 4 | 1 | 1 | 1 |
| Middens, Gutterlands and Sluiceworks – Rootdeep | 1 | 1 | 1 | 1 |
| *Later:* each wall – its iterator's interior | 5 | 1 | 1 | 1 |
| *Later:* each interior – Twin Spires | 1 | 1 | 1 | 1 |

For the first two rows, "up" means leaving the Gutterlands and "down" means entering them. The two wall-to-Canopy gates are sideways, so both directions match.

- **The Forebear's climb gets stricter.** The spires ask for 4 rather than 5, because food is scarce in the Crown and one death shouldn't end the attempt.
- **The Canopy is the expensive shortcut.** It skips the bottom of either wall, so it costs the most in both eras.
- **The Heir's first gate is free.** He starts hungry with almost nothing to eat, so a higher gate could trap him.
- **The Heir's main routes back up cost 1,** so he can always return to check the key.
- **The Rootdeep costs 1.** The Forebear can find the deep gate early, and the pattern is the only lock on the ending.

**Failed gates in the Heir's era.** Tie them to what the Forebear did, so they read as consequences. These need no karma, and predators can come through:

- Lantern's tower climbed: the falling wall smashes the Middens – West Wall gate open.
- Still Water's tower climbed: her lean pulls the West Wall – Cable Canopy gate open.
- Sluice left open: the flood bursts the Gutterlands – Sluiceworks gate.

**Building it:** the game reads two numbers per gate from `world/gates/locks.txt`, one for each side of the room, and the same file serves every slugcat. The Heir's numbers need a small hook at `RegionGate.customKarmaGateRequirements`. When filling in the file, check in the game which number faces which region.

### Wall size

The plan says to count the original's screens and double them. The rooms in its main vertical run add up to 919 tiles, at roughly 35 tiles per screen.

| | Original Wall | Each new wall | Each of 4 bands |
| --- | --- | --- | --- |
| Tiles | About 920 | About 1,840 | About 460 |
| Screens tall | About 25 | About 50 | 12–13 |

These figures are height only. Some rooms are wider than one screen, which is why the region table counts 32 for the original. They leave out The Leg, the separate stretch below. The original has only two shelters, `UW_S03` and `UW_S04`, so the West Wall has three: in the Skirt, halfway up in the Face, and in the Crown. The East Wall has three as well: off the downpipes, off the gutters, and at the top.

## Build order

Milestones 1 to 5 follow the plan's first five steps. Its sixth, the whole map, is split into 6 to 12. Don't start a milestone until the previous one passes.

### 1. Two slugcats in the original map
**Passed on Dec 23, 2026.**

- [x] Mod project, installed to the game's mods folder
- [x] Forebear: slate blue (sky blue until December 24, 2026), 4 pips to sleep, 7 max
- [x] A scarf of old rope with a loose end, a tail that darkens to the tip and dark hands, chosen by the user on December 25, 2026
- [x] Heir: rust, 3 to sleep, 8 max, locked until the Forebear finishes
- [x] A debug command that marks the Forebear as finished

Both start in Outskirts (`SU_C04`) for now, to make testing quick.

To test, with SlugBase, Dev Console and Downstream turned on in the Remix menu:

- [x] The campaign menu shows both, with the Heir locked
- [x] The Forebear is slate blue with a 4/7 food meter; eat, hibernate, quit and reload
- [x] In Dev Console, `downstream_forebear finished` unlocks the Heir once the campaign menu is reopened
- [x] The Heir is rust with a 3/8 food meter; eat, hibernate, quit and reload
- [x] Reset the Forebear's save, restart the game, and the Heir is still unlocked


**Pass:** each one hibernates, saves and reloads correctly.

### 2. The Heir's food speed
**Working in the game on Dec 23, 2026.** The speed numbers match the plan's table.

- [x] Speed and colour follow food, including quarter pips
- [x] Starving speeds from decision 2

To test, as the Heir. In Dev Console, `food 1` adds a pip, which saves hunting:

- [x] Running, pole climbing and tunnel crawling all get faster with each pip
- [x] He has the Saint's shaggy fur. It is on the head, as the Saint's is, and needs Downpour or The Watcher. Seen in the game on December 25, 2026
- [x] His tail darkens to the tip, like the Forebear's, whatever his colour is
- [x] Fur fades from rust to amber over about two seconds, and matches when leaving a pipe
- [x] After hibernating he wakes slower and duller than he went to sleep
- [x] Starving greys his fur and holds him to 1.27× until the meter is full, then he jumps to 1.75×
- [x] The Forebear's speed and colour never change with food


**Pass:** testers can tell how full he is without looking at the meter.

### 3. One room in two eras
**Passed on Dec 24, 2026,** played in sessions 1 to 3 and 6. Recording, limits and saving also have their own tests outside the game.

- [x] Record, lock and inherit, for spears only
- [x] Rusted pole object
- [x] Three timelines, with different settings for the test room, `SU_C04`

In Dev Console, `downstream_history` lists what is recorded, locked and inherited. `downstream_forebear finished west` (or `east`), typed while playing the Forebear, locks his history.

An Heir keeps the first history he gets. To see a newer one, restart his game from the campaign menu.

To test:

- [x] A spear the Forebear sticks in a wall is a rusted pole for the Heir, in the same place, and he can climb it
- [x] `SU_C04` looks colder after `finished west`, and greener and wetter after `finished east`
- [x] Die after placing a spear: it is not recorded
- [x] Quit mid-cycle after placing a spear: it is not recorded
- [x] Starve after placing a spear, then die: it is not recorded. Starve, then survive the next cycle: it is
- [x] Pull a spear out: it is forgotten
- [x] Reset the Forebear's save: the Heir keeps his poles
- [x] Finish a second Forebear run: an Heir already playing keeps his old poles, and a restarted Heir gets the new ones

**Pass:** all of these behave, and testers notice the pole without being told.

### 4. Three screens of wall
Built in 0.4.0. **Passed on Dec 24, 2026,** played in sessions 1, 3 and 6.

- [x] One test room, three screens tall, so climbs and glides aren't cut up by pipes. `SU_WALLTEST` hangs off Outskirts until the West Wall is a region
- [x] Tether spool, and its vine-covered version for the Heir
- [x] Sail seed and updrafts
- [x] Redrawn with Rained's tiles

How the gear works:

- **Tether spool:** throw it with up held to hook what is overhead, sideways to hook a wall, or with down held to hang it over the ledge you stand on. One use, one screen long at most. If it hooks nothing, it falls and can be thrown again.
- **Sail seed:** hold jump in the air to glide, and down to dive. An updraft lifts an open sail. Three hard landings tear it.
- **Ropes:** each slugcat's ropes stay for his whole campaign, up to 30 per region. Reaching a tower copies the Forebear's into his history.

To test:

- [x] Both ways up work: ropes through the gaps, and sails in the updrafts
- [x] Gliding down, diving and landing feel right
- [x] A rope is still there after hibernating, and gone after dying
- [x] The Forebear's rope is a leafy vine for the Heir, in the same place
- [x] The wall's pipe leads back to `SU_C04`

**Pass:** climbing up and gliding down are both fun with no goal.

### 5. A small complete slice
Built in 0.5.0. **Passed on Dec 24, 2026,** played in sessions 2, 3 and 5.

- [x] Gutterlands and the West Wall's Skirt, in both eras: ten rooms, with their own maps
- [x] Three kinds of creature (lizards, scavengers, and what moves into an emptied den), one karma gate, two shelters
- [x] Five recorded changes: spears, ropes, a stash, a lizard den, scavenger reputation
- [x] A stand-in tower at the top that locks history and unlocks the Heir

The way up at first was one straight path of ten rooms. Milestone 5b replaces its Gutterlands half. On the wall it was `GATE_DMID_DWWL` → foot `DWWL_A01` → the climb `B01` (shelter `S01`) → tower `T01`, until milestone 6 built the rest.

- **Stand-ins:** the Heir started in a stand-in tower, so that the way down could be tested early. The Twin Spires replaced it on December 24, 2026.
- **Learning the gear:** the first rope is in the first room, under a hollow in the roof with fruit in it. The first sail seed lies by the door at the foot of the wall, beside a small updraft where falling costs nothing.
- **Stashes:** up to 12 items per shelter that would last for centuries: rocks, spears, bombs, lanterns, masks, pearls and climbing gear. Recorded when he hibernates, leaves the region or lights the lamp.
- **Lizard dens:** a den is wiped out once as many lizards are killed as lived there. For the Heir, egg bugs and a centipede have moved in.
- **Scavengers:** the Heir starts with the reputation the Forebear ended on, region by region.
- **The lamp:** the Forebear stands beside it for two seconds, and his story ends there. The key flashes through twice, about 22 seconds, or less if he walks off. Then the campaign menu opens on the Heir. If he dies beside it first, the cycle ends as usual. As in the base game after an ending, his save can still be continued from his last shelter, and lighting a lamp again updates the history.
- **Rooms:** `tools/build_rooms.sh` lays them out and has Rained draw them, then `tools/check_rooms.py` checks them.

To test (start both campaigns again, because old saves stay in Outskirts):

- [x] Every pipe and the gate lead where they should, and both shelters work
- [x] The practice updraft teaches the sail seed
- [x] The lamp unlocks the Heir, and the Heir starts in the tower
- [x] The Heir finds the stash once, and not again after hibernating
- [x] An emptied den holds egg bugs and a centipede
- [x] Killing scavengers as the Forebear makes them hostile to the Heir

**Pass:** testers finish the climb and want to come back down. This is a checkpoint for private testing, not a public release.

### 5b. The rest of the Gutterlands
50 rooms and 75 screens in all, 4 of them shelters. Added after the first play of milestone 5, which felt too linear and too grey.

- [x] A look after Garbage Wastes: rubbish heaps, black inside, rust and dead growth, and real light and shadow. Built in 0.5.1
- [x] The first 17 rooms, in loops, with 3 shelters. Built in 0.5.1
- [x] All 14 ordinary rooms reshaped after studying how the game's own are laid out: tighter, with a second way through each. Built in 0.5.2
- [x] Four sets of materials instead of one: the dump (`A01`, `A02`, `A06`, `A08`, `B04`), drains (`A05`, `A07`, `A09`), rooftops (`B01`, `B02`, `B03`) and works (`A03`, `A04`, `C01`, `C02`, the gate). Built in 0.5.2
- [x] The Middens gate moved to the west end, with a junction, `C02`, and a shelter, `S04`. Built in 0.10.1
- [x] Does it still feel linear? No, settled by playing it on December 23, 2026
- [x] The way up to the Cable Canopy, from the roofs of `DGUT_B02`. Built on December 24, 2026, not played yet
- [x] The remaining 31 rooms, including the way to the Rootdeep. Built on December 24, 2026, not played yet. The way to the Sluiceworks is in, from `DGUT_A09`
- [x] Names for the parts of the Gutterlands and the Middens, and region names that wait for the view. Built on December 24, 2026, not played yet

The start is in the middle, so the first choice is which way to go. Two ways lead west to the gatehouse, `DGUT_C01`, and the Middens gate:

- **Over the heaps:** `A01` → `A02` (shelter `S01`) → `A06` → `C01` (shelter `S04`). Open to the sky.
- **Under them:** `A01` → `A05` → `A08` → `C01`. Wet, then a climb. `B04`, a larder, is off `A08`.

Two ways lead east to the tank, `DGUT_A09`, and the Sluiceworks gate:

- **Dry:** `A02` → `A03` → `A04` → `A09`. Short, with a lizard in each of the first two.
- **Wet:** `A05` → `A07` (shelter `S02`) → `A09`. Tight, with few lizards.

A third loop runs over the top of the east side: `A06` → `B01` → `B02` (shelter `S03`) → `B03` → `A04`. `C02` joins it to `A03`.

One long loop goes round the outside of all of that, in four parts. None of it needs gear:

- **The terraces, `D`:** somebody's water gardens, green and open to the sky, over the west side. `C01` → `D01`, a fish ladder, → `D02`, ponds, → `D03`, an aqueduct, → `D04`, two great bowls, → `D08`, a downspout, → `B01`. `D06` and `D05` go underneath. `D07`, off `D05`, is where the Forebear lived until the flood.
- **The cisterns, `F`:** tanks on legs and a hall of pillars, beyond the east end. `B03` → `F01` → `F02`, a ball on legs, → `F04`, a fallen water tower that is now a bridge, → `F07`, a lookout with a dead end. `F03`, the hall, → `F05`, a water wheel, or → `F06`, a siphon, → `F08`, which goes down to the marsh.
- **The marsh, `G`:** the lowest ground. `F08` → `G01`, reeds, → `G02`, a raft of rubbish, → `G03`, a dead tree, → `G04`, a sinkhole. `G05` leads back up to the tank at `A09`. `G06` and `G07` go on to the drains.
- **The storm drains, `E`:** dark brick pipes under everything. `A08` → `E01`, a catchpit, → `E02`, the main, → `E04`, a ring, up to `A05`, or on to `E06` and the marsh. `E03` and `E05` go down to `E07`, where the brick gives out, and `E08`, the gate to the Rootdeep. It comes out in `DROT_A03`.

### Names on the way in
The game shows a region's name in the first room that has one. Past the original game's gates, shelters aside, that is straight away 26 times out of 36, and a room or more later the other 10. "The Wall" waits three rooms after Five Pebbles, for the open air. Ours are quiet only where there is something to wait for:

| Region | Where the name waits |
| --- | --- |
| West Wall, East Wall | From the foot, for the first open air: `B01` or `C01` in the west, `A02` or `B01` in the east |
| Cable Canopy | From the ground, for the first cable with nothing under it: `B01`, `B02`, `B03` or `B04` |
| Sluiceworks | From the Gutterlands, for the dam, `B01` |
| The Rootdeep | For the root hall, `A02`, or the drowned gallery, `B01`. The Heir's last room, `E01`, has no name |
| The Middens | Only from the Rootdeep, for daylight |

The Twin Spires and the Gutterlands show theirs straight away, and so do the other ways into the ones above.

- **Parts with their own names in the Gutterlands:** The Terraces, Storm Drains, The Cisterns and The Marsh. In the Sluiceworks: The Flight, Pump Halls, The Deeps and The Tailrace. In the Rootdeep: The Black Lake and The Buried Temple. In the Middens: The Diggings, The Crane Yard, The Buried Street and The Engine Halls. The rooms that lead into each are quiet, so the name comes with the view.
- **Shelters have no name,** as in the original game, so the cycle number shows on the way out of one.
- They are `Named` and `Quiet` in each region's file.

To test:

- [x] The gatehouse is reached from both sides, and the gate in it leads west into the Middens

**Pass:** testers get to the gate by different routes, and come back to a room they know from a side they didn't expect.

### 6. The west climb
About 175 new screens, in rough rooms.

- [x] The first 13 rooms of the Middens, with 2 shelters, a toll and a merchant. Built in 0.6.0, not played yet
- [x] Karma gates on both sides of the Middens, in place of the one that joined the Gutterlands straight to the wall. Built in 0.6.0
- [x] The rest of the Middens: 31 rooms and 4 shelters, 50 rooms and 99 screens in all. Built on December 24, 2026, not played yet. The ways to the Rootdeep, from `DMID_C03`, and up to the Cable Canopy, from the top of `DMID_B02`, are in
- [x] The rest of the West Wall: 22 rooms and 71 screens in all, with 3 shelters. Built on December 24, 2026, not played yet
- [x] The west half of the Twin Spires: 9 rooms and 21 screens, with a shelter. Built on December 24, 2026, not played yet
- [x] The gate from the West Wall to the spires, at `DWWL_E02`
- [x] The gate from the West Wall to the Cable Canopy, inside the cable that is made fast to the orb, `DWWL_C06`
- [x] The real tower replaces the stand-in, locks history and shows the key

Three ways lead through the Middens, and they cross at the camp, `DMID_A04`, and the press, `DMID_A05`:

- **Through:** `A01` → `A02` → `A04` → `A05` → `A06`. Short, with scavengers all the way and a toll before the gate.
- **Over:** `A02` → `B01` → `B02` → `B03` (shelter `S02`) → `A06`. Along the tops of the heaps.
- **Under:** `A01` → `A03` (shelter `S01`) → `C01` → `C02` → `C03` → `A05`. Burrows, then an old railway tunnel. Dark, with nobody to pay.

`D01`, off the press, is the merchant. A crawlway under `A06` gets past the toll.

Two longer ways go round the outside, one over the top and one far below. Neither needs gear:

- **The diggings, `E`, then the crane yard, `H`:** open sky, above the heaps. `A01` → `E08` → `E01`, a pit cut in terraces, then either `E02` → `E04` or `E03` → `E05` to `E06`, the bucket wheel. Then `H01`, stacks of containers, and `H02`, a crane over a buried hull. `H03` → `H06` → `H07` comes down to the toll at `A06`. `E01`, `E03` and `H04`, the smelter, also drop back to `A02`, `B01` and `B03`. Shelters `S03`, off `E07`, and `S06`, off `H08`. `H05`, the crane's cab, is a dead end with a view.
- **The buried street, `F`, then the halls, `G`:** dark all the way. `A03` → `F01`, a stairwell, → `F02`, the street, → `F04`, an arcade, → `F07`, a clock tower, → `G01`, a vault. `F03`, `F05` and `G07` are cellars, baths and a flooded cutting underneath. `G01` → `G05`, a fan shaft, climbs back to the railway at `C03`. Shelters `S04`, off `F08`, and `S05`, off `G04`.

**Miros birds hunt in the vault, `G01`, and the roundhouse, `G02`,** in the Forebear's time only. There are 7, and they come out of the tunnels at the open ends. Trenches under the vault's floor are the way past them. The Heir finds black lizards or a red centipede in the vault instead.

The West Wall has two ways up in each band, and they meet at the top of each. **Outside is the main way,** because the view is what the wall is for. It needs ropes or sails, and has most of the food and gear and two of the shelters. **Inside is the harder way.** It needs no gear and is out of the cold, but it is long and dark, with little to eat, and dropwigs, spiders and centipedes wait along it.

| Band | Outside | Inside |
| --- | --- | --- |
| Skirt | `A01` foot → `B01` climb (shelter `S01`) | `A01` → `A02` boilers → `A03` flue → `A04` grilles |
| Face | `C01` lip → `C02` sheer, six screens tall (shelter `S02`) | `C01` → `C03` ribs → `C04` fan hall |
| Between them | `C05` overhang → `C06` the orb → `D05` weathervane | `C05` → `D01`, on foot |
| Cloudline | `D01` cloud step → `D02` blind climb, five screens tall | `D01` → `D03` ducts |
| Crown | `D04` missing section → `E01` → `E02` colonnade (shelter `S03`) → gate to the west spire | `E01` → `E03` relay → `E02` |

- **From `C02` up, the open rooms have no floor,** only ledges under the doors and what has to be walked across. Falling past them kills, as on the game's own Wall. `C01` still has a floor, and so has the walkway of `E02`.
- **`E01` can't be avoided.** It is above the clouds, and nobody gets up it on foot. Going down it needs no gear.
- **It never rains in the Crown,** but the Heir still freezes there. There is hardly any food.
- **The wall is about 30 screens tall,** not the 50 in the plan. Some rooms are wide instead.
- **Each of the three climbs is made of different things:** `C02` of machinery bolted to the wall, `D02` of rails and gangways, and `E01` of a few huge pieces. All three used the same slab at first, and it was noticed at once.
- **The orb, `C06`,** is this wall's answer to the one in the game's `UW_J01`, with four floors and a pack of yellow lizards. It hangs over open sky with no floor under it, so a fall kills. The way in is up through the wall and out along its arm, or down the mast from `D05`. The broken ledge at the bottom door is too far down to reach it, even by rope. That is the Forebear's. The Heir finds it hanging lower, by its bent arm.
- **Vultures** hunt the Forebear outside. A red lizard lives in `D04`.

**The Twin Spires,** `DSPR`, are one region in two halves that don't meet. The west one is below, and the east one under milestone 9. A wall has rock on one side and sky on the other, but a spire is a thin mast with sky on both, so the way up goes round it and through it. Outside needs gear and has no floor, and inside needs none and is harder, as on the walls. The two ways meet in the middle and again near the top. No rain gets that high.

| West spire | Outside | Inside |
| --- | --- | --- |
| Lower half | `W01` causeway → `W02` stays, three screens tall | `W01` → `W03` relays |
| Landmark | `W04` the bells (shelter `S01`) | the same room |
| Upper half | `W05` counterweights, three screens tall | `W04` → `W06` winding drums |
| Top | `W07` quarters → `T01` the lamp | the same rooms |

- **Everything on it hangs,** and some has fallen: a hung bridge, cables, bells and weights. It is climbed by rope, and nothing works any more.
- **The mast leans in `W02`, and has snapped.** Its top half hangs beside the stump, and the way up crosses from one to the other.
- **The bells** are what this tower called with before it had lamps. The way up is inside the biggest, by its own rope.
- **The rot has started in the relays,** in the Forebear's time, and nobody has admitted to it.
- **The quarters are the Heir's home.** Two lanterns there are lit in his time, and another beside the bed he wakes in.

To test:

- [x] Both gates open, and ask for the right karma on each side: 2 and 1, then 3 and 2. The way on is to the left
- [x] The in-game map shows the same karma for them
- [x] The toll stops the Forebear and lets him by once he pays, and the merchant trades
- [x] Scavengers get about on the scaffolding without getting stuck
- [x] The colours change gradually from the start to the wall
- [ ] Every new pipe on the West Wall leads where it should
- [ ] The inside way can be done with no gear, from `A01` to `D04`, and is harder than the outside
- [ ] `C02`, `D02` and `E01` can be climbed with a rope, and with a sail, using what lies about in them
- [ ] The clouds in the Cloudline and the Crown look right, and no rain falls in the Crown
- [ ] The Heir gets from `DSPR_T01` to the Middens gate on foot, and can sleep often enough to open it
- [ ] Three shelters feel hard but fair

**Pass:** the Forebear can climb from the Gutterlands to the spire, with the wall taking about four cycles.

**The cycle timer above the clouds** turns to empty circles for the Forebear, as it does at the top of the original wall: in all of the Twin Spires, the two gates into them, and rooms `E01` to `E03` on both walls. No rain falls in any of them. It follows the game's own setting, which comes with Remix ("Hide rain timer in safe areas"). The Heir always keeps his timer, because the weather up there can kill him.

### 7. The way down and the ending
About 70 new screens, plus the Heir's versions of the west regions.

Started in 0.7.0, before the rest of milestone 6. The first version was played in sessions 2 and 3, and passed. The longer way down and the last room are newer, and only scripts have been through them.

- [x] The Heir starts at the top of the tower
- [x] The Heir's karma gate values, for the gates that exist
- [x] The key: five symbols flashed by the lamp, painted in the tower for the Heir, and three worn copies on the way down
- [x] The deep gate, which floods its chamber after three wrong tries
- [x] A simple ending: light, then the credits
- [x] A proper last room. `E01` was a two-screen cave with a light in it. It is now a slow fall down a shaft five screens deep, past the five symbols of the key, to the Forebear waiting in the one light at the bottom. It gets darker and quieter on the way. `src/Gate/Ending.cs` runs it. A script has played it in the real game from the balcony to the credits, but no person has.
- [x] The first 6 rooms of the Rootdeep and a shelter, with a gate from the Middens
- [x] The rest of the Rootdeep: 13 rooms, one of them a shelter, with the way to the Sluiceworks. Designed on December 24, 2026, not played yet. The ways to the Gutterlands, from `DROT_A03`, and to the Sluiceworks, from `DROT_B01`, are in
- [x] Heir versions of the Middens, West Wall and west spire: 21 rooms have another shape in both of his futures. Built on December 25, 2026, not played yet. The list is under milestone 10

How the key works:

- **The pattern** comes from the number the game gives each new save, so dying can't change it. It is locked with the rest of his history. An Heir with no recorded key gets one of his own.
- **At the gate,** stand still under a symbol for just over a second to choose it, and step away before choosing the same one again. Five marks by the door fill as he goes. A wrong set turns red and clears.
- **For the Forebear** the gate works the same way, but never opens.
- **The worn paintings** are in the lookout (`DMID_B03`, 1st and 4th), the press (`DMID_A05`, 2nd and 5th) and the root hall (`DROT_A02`, 1st, 3rd and 5th).

Two ways lead down from the Middens' depot, `DMID_C03`, through `GATE_DMID_DROT`:

- **Dry:** `A01` → `A02` root hall (shelter `S01`) → `D01` the last train → `D02` the chasm → `D03`, where the digging stopped → `H01` the long steps → `H03` the weights → `C01`, the deep gate.
- **Wet:** `A01` → `A03` crawls → `B01` drowned gallery → `G01` the shore → `G02` the black lake → `H02` the drowned court (shelter `S02`) → `C01`. The leak, `G03`, goes round under the lake.
- **Between them:** the great roots. `D01` → `F01`, inside a hollow one → `F02`, the hall of roots → `F03`, the tangle, over the lake. `D02` leads down to `F02` as well, and `F02` across to `H01`.

Until December 24, `A02` and `B01` led straight to the gate. The buried temple, `H`, was built round it, and every way down goes through that now.

`E01` is beyond the gate, and is where the story ends.

To test. `downstream_key` in Dev Console lists the right symbols, counting from the left:

- [x] The lamp flashes five symbols, over and over, and the Heir's painting in the tower shows the same five
- [x] The three worn paintings agree with it
- [x] The gates ask the Heir for 3, then 2, then 1 on the way down
- [x] The right five open the deep gate, and three wrong tries flood it until the next cycle
- [x] There is time to swim out of the flood
- [x] The ending plays the credits, and the Heir's save shows as finished
- [x] As the Forebear, the gate never opens

**Pass:** the whole game can be played from start to finish on one route, and testers open the deep gate without help. Another checkpoint, still private.

### 8. The Sluiceworks
About 65 new screens.

Started in 0.8.0, before the rest of milestones 6 and 7. The sluice and the first 7 rooms were played in sessions 3 to 5, and passed. The other rooms have only been tried by scripts.

- [x] The great sluice, which floods or drains the low regions for the Heir
- [x] The first 7 rooms and 2 shelters, with a gate from the Gutterlands
- [x] The rest of the region: 31 rooms, 2 of them shelters, with the way to the Rootdeep. Built on December 24, 2026, not played yet
- [x] The Leviathan in the deepest pool, `G04`, for every era. The pool only drops 14 tiles when the sluice is shut off and is never dry, so there is no skeleton. It comes in from the open sea past the tower, where the pool has no bottom, and nobody has to swim there

How the sluice works:

- **The wheel** is on top of the dam, `DSLU_B01`. The Forebear stands still beside it for about two seconds to turn it, and can turn it back as often as he likes. The Heir finds it rusted.
- **Where it is kept:** in his recording, so dying before he next sleeps undoes it. It is locked with the rest of his history.
- **The water** in each low room has three levels: the usual one, drained and flooded. They are set in the room layouts with `Sluice(drained, flooded)`.

| | Forebear | Heir |
| --- | --- | --- |
| Shut | Usual water | Dry, except behind the dam |
| Open | Flooded | Flooded |

- **Rooms it changes:** twelve in the Gutterlands (`A01`, `A02`, `A03`, `A05`, `A09`, `E02`, `E04`, `G01`, `G02`, `G03`, `G05` and `G07`) and all of the Sluiceworks but `A03`, `D01`, `F01`, `F06` and the shelters. The deepest pool, `G04`, only drops 14 tiles when it is drained. The dam works the other way round: opening it empties the dam's own room.
- **Creatures:** leeches, jetfish and salamanders are gone from rooms that dried out.
- The room check walks through every room at all three levels.
- **Routes:** each room's file holds the ways creatures can take through it at its usual level. `mod/world/downstream-water` has the same for the other levels. `tools/bake_rooms.py` makes both, and has to be run again after a room's walls or water change.

Routes from the gate, `GATE_DGUT_DSLU`, to the dam:

- **Through:** `A01` → `A02` → `B01`. Along the towpath, or swimming from lock to lock.
- **Over:** `A01` → `A03` (shelter `S01`) → `B01`. Dry.
- **Under:** `A02` → `C01` → `C02` (shelter `S02`) → `B01`. Long dives.

`D01`, past the dam, leads to the East Wall. Built in 0.9.0.

The rest is four parts, two above the dam and two below:

- **The Flight, `E`:** the open canal over the top. `A03` → `E01` → `E02` lock staircase → `E03` dry dock with a ship in it (shelter `S03`) → `E04` boat lift → `E06` basin → `E07` swing bridge → `E08` → `D01`. The legging tunnel, `E05`, goes under it from `E01` to `E04`.
- **Pump Halls, `F`:** down from `D01`. `F01` → `F02` screws → `F03` beam engine → `F07` filter beds → `G05`. Or `F01` → `F04` valves → `F05` boilers → `F03`. The gauge room, `F06`, is over the boilers.
- **The Deeps, `G`:** down from `C01` and `C02`. `G01` siphon → `G02` settling hall → `G04` deepest pool → `G05` drowned lock → `H01`. Or round by the bell, `G03`, and the grids, `G06`. Or by the mussel beds, `G07`, and the sump, `G08`.
- **The Tailrace, `H`:** where the brickwork gives out and the water cut its own way. `H01` → `H02` undercut → `H04` stilling pool → `H05` old river → `H06` → the gate to the Rootdeep. Or by the broken culvert, `H03` (shelter `S04`).

To test. `downstream_sluice open` or `shut` in Dev Console sets it for either campaign:

- [x] The wheel turns, the gate rises, and the dam's water goes down
- [x] A few rooms away, the Gutterlands' low road is flooded and can still be crossed
- [x] Shutting it again brings the usual water back
- [x] Dying after turning it undoes it
- [x] The Heir finds the lowlands flooded if it was left open, and dry if not
- [x] The gate asks the Forebear for 3 going in and 1 coming back, and the Heir for 1 going in and 2 coming back

**Pass:** the Heir can get through the lowlands with the sluice open or shut.

### 9. The east side
About 155 new screens.

Started in 0.9.0, before the rest of milestones 6, 7 and 8. The choice of tower and the first rooms were played in sessions 4 and 5, and passed. The rest has only been tried by scripts.

- [x] The Forebear can choose either tower
- [x] The Heir starts in the tower the Forebear climbed
- [x] The first 6 rooms and 2 shelters of the East Wall, with a gate from the Sluiceworks
- [x] The rest of the East Wall: 21 rooms and 61 screens in all, with 3 shelters. Built on December 24, 2026, not played yet
- [x] The east half of the Twin Spires, with the real tower and its gate at `DEWL_E02`: 9 rooms and 21 screens, with a shelter. Built on December 24, 2026, not played yet
- [x] The gate from the East Wall to the Cable Canopy, along the cable that caught the ring, `DEWL_C06`
- [x] The Cable Canopy, linking the two walls: 22 rooms and 3 shelters, 57 screens in all. Built on December 24, 2026, not played yet
- [x] The linewalker, the creature planned for the Canopy. Built on December 25, 2026, not played yet
- [x] Live coils drawn with the game's own coil pieces, with hubs at their ends and machinery behind, in `DEWL_C03`, `C04`, `C05` and `E03` and `DSPR_E03` and `E06`, and the Heir's `DEWL_C03`, `C05` and `DSPR_E06`. Built on December 26, 2026, and photographed in the real game by a script, not played yet

**The Cable Canopy,** `DCAN`, is what is left of the cables strung between the two iterators. It has four gates: the Gutterlands and the Middens below, and one wall at each end. Above the moorings nothing has a floor.

| Part | Rooms |
| --- | --- |
| Moorings | `A01` mooring (Gutterlands gate), `A02` bottlescrew, `A03` slack, `A04` tie-down (Middens gate, shelter `S01`), `A05` winch house |
| Tangle | `B01` nest, `B02` net, `B03` core, `B04` spool, `B06` hut (shelter `S02`) |
| Middle | `X01`, the crossing, where every cable meets and both walls can be seen |
| West | `C01` long span → `C02` cable car → `C03` birdcage → `C04` saddle (West Wall gate) |
| East | `D01` twin span → `D02` insulators → `D04` clamp (East Wall gate, shelter `S03`). `D03`, a fallen pylon, goes there straight from the net |
| Over the top | `B05` tackle → `E01` high mast → `E02` aerie, then down to `D02`. `E01` is the only room that has to be climbed with gear |

- **Two ways up from the bottom:** by the spool, `A02` → `B04` → `X01`, or inside the cable, `A03` → `B03` → `X01`. The winch house and the core are dark, and have centipedes in them.
- **The Heir's cables have come down.** 13 of the 22 rooms have another shape in both of his futures, with the same ways out. The list is under milestone 10. The moorings are the same, because they were on the ground already.
- **Colours** go from the Gutterlands' brown at the bottom to the walls' dusty ones at the gates, a little at a time.
- **The west half is as cold as the West Wall** for the Heir. The crossing and everything east of it only has rain.

How the choice works:

- Each lamp belongs to its own side. If the Forebear lights both, the last one counts.
- After a west ending the Heir starts in `DSPR_T01`, and after an east one in `DSPR_T02`, with the painted key on the wall of either. Once he has slept in a shelter, he wakes there as usual.
- He can cross to the other side at the bottom. All three worn copies of the key are on the west side or in the Rootdeep, so the east will need its own.

This is the side of the iterator that still works, where the West Wall is the dead one. Like the West Wall it has two ways up in each band, which meet at the top of each, and no floors in the open rooms from `C01` up:

- **Outside is the main way,** for the view. Water runs off everything, and warm air rises up the whole wall, so it is climbed by flying from one updraft to the next. Ropes are for when that goes wrong.
- **Inside is the harder way.** It needs no gear, and it is lit and level, but it is still switched on. Coils kill at a touch, and in `C04`, `D03` and `E03` there is hardly any weight, so jumps go further than they should.

| Band | Outside | Inside |
| --- | --- | --- |
| Foot | `A01` runoff → `A02` downpipes, three screens tall (shelter `S01`) | `A01` → `A03` lamp gallery → `A04` lift shaft |
| Shed | `B01` gutters (shelter `S02`) → `C01` weir → `C02` the long glide, five screens tall | `C01` → `C03` switch room → `C04` coil shaft |
| Between them | `C05` aqueduct → `C06` the ring | `C05` → `D01`, through the halls behind it |
| Cloudline | `D01` rain steps → `D02` spouts, five screens tall | `D01` → `D03` pumps |
| Crown | `D04` reservoir → `E01` vent stack → `E02` signal deck (shelter `S03`) → gate to the east spire | `E01` → `E03` conduit → `E02` |

The ring is this wall's landmark, as the orb is the west's: a huge broken wheel standing out over the drop. One of its missing pieces has fallen as far as the wall and stuck. Warm air goes straight up through the gaps. `E01` is the only way past the reservoir, and has to be climbed with gear.

The east spire has the same shape of route as the west one, but this tower still sends, so in the Forebear's time nothing on it is broken and everything matches from side to side:

| East spire | Outside | Inside |
| --- | --- | --- |
| Lower half | `E01` fins → `E02` condensers, three screens tall | `E01` → `E03` fuses |
| Landmark | `E04` the great dish (shelter `S02`) | the same room |
| Upper half | `E05` chimney, three screens tall | `E04` → `E06` lens hall |
| Top | `E07` listening hall → `T02` the lamp | the same rooms |

- **It is flown rather than climbed.** Warm air comes off the fins, up past the rims of the condensers, and up the hollow mast in `E05`, which has no bottom.
- **The great dish** is two screens across and faces up. The way on is through a hole in the middle of it, then up the mast of its horn.
- **Inside is still live:** coils in `E03`, and coils and weak gravity in `E06`.
- **The listening hall** is where they sat to hear what the dish brought in: seats in rings, going down to the middle of a dome.

The iterators are on the outer sides of the map, so this wall is on the right with the sky on the left. The West Wall is the other way round, since 0.10.1.

To test. `downstream_forebear finished east` in Dev Console is the quick way to an east Heir:

- [x] The gate asks the Forebear for 3 going in and 2 coming back
- [x] Both ways up work, and it is clear which rooms need gear
- [x] In `A02`, a sail can change from the first updraft to the second
- [x] In `B01`, a sail from the top of the mast reaches the second or third step
- [x] The east lamp flashes the key, and saves an east ending
- [x] The Heir then starts in the east tower, in the wetter, greener world, with the same key on the wall
- [x] A west ending still starts him in the west tower

**Pass:** both towers can be climbed and descended, and testers see that they had a choice.

### 10. The two futures
Few new rooms. This makes the choice of tower matter.

Started in 0.10.0. The weather, the failed gates that existed then and the scavengers were played in sessions 2 to 6, and passed. The fallen rooms, the third failed gate and Still Water have only been tried by scripts.

- [x] The west future's weather: creeping cold in the west and lighter rain everywhere else
- [x] The leaning wreck. Still Water stands far off behind the East Wall and the tops of the spires: whole for the Forebear, leaning for the west Heir, fallen for the east one. `src/Looks/StillWater.cs` puts her there, and `tools/still_water.py` draws her
- [x] The east future: deep cold in the west, short days and violent rain in the east, and the fallen wall across the Middens
- [x] Three failed gates
- [x] The scavenger town or ruin, and the first lizard changes
- [ ] The same for the rest of each region as it is built. The Middens, both walls, the Cable Canopy and the Twin Spires have fallen rooms now. The Gutterlands, the Sluiceworks and the Rootdeep keep the Forebear's shapes for both Heirs, and nobody has decided whether they should

What decides what:

| | West ending | East ending |
| --- | --- | --- |
| Length of a day | 1.1 times as long | 0.78 times as long |
| West Wall, the Middens and the west of the Cable Canopy, in the open | Creeping cold (0.35 of Saint's) | Deep cold (0.6 of Saint's) |
| Everywhere else | Rain at 0.7 | Rain at full strength |
| `GATE_DMID_DWWL` | Works | Smashed: no karma needed, and a white lizard has come through |
| `GATE_DWWL_DCAN` | Pulled open: no karma needed, and a yellow lizard has come through into `DCAN_C04` | Works |
| `DMID_B01`, `DMID_A06` | As they were | Under Still Water's fallen wall |

**What has fallen by the Heir's time, in both futures.** Every room keeps its size and its doors, and there is still a way down through all of them. Most need no gear going down.

| Place | Rooms |
| --- | --- |
| West spire | `W01`: the yard fell through the causeway. `W02`: the top half of the mast lies across the gap as a ramp. `W04`: the biggest bell is on its side, and the way goes through it. `W05`: one weight is gone, one slipped and one is wedged. `W07`, home: more bunks knocked through, and another row |
| West Wall, top | `E02`: more of the roof and two columns are down. `E01`: the slanted pillar broke on the ledge. `D05`: the bridge is gone, so it takes a sail and an updraft. `D04`: the pillar is gone |
| West Wall, middle | `C06`, the orb: its strut snapped, so it swung down until half the strut jammed against the wall and caught it. The arm is a ramp now, and the gate to the Canopy hangs alone on its cable. `D02`, `C02`: gangways and machines hang lower or are gone. `C05`: the middle of the gantry is gone, with two cables to swing across on. `C04`: the fan is off its bearing. `C01`: the hanging lump is in the street |
| Middens | `B02`: the stilt village collapsed. `C02`: the water is lower. `C03`: the hanging carriage dropped. `E02`: the bucket turned over and jammed further down. `E05`: the pond has mostly drained. `H06`: the hull has been stripped further |
| Cable Canopy | `B01`: the nest tipped over when a cable slipped out from under it. `B02`: most of the net tore, and the carriage went nose down through the bottom. `B04`: the spool ran out and fell against the ledge. `B05`: the bottom pulley came off and rolled. `B06`: the hut hangs from one corner of its roof. `X01`: two of the three cables parted, and the knot's heart split. `C01`, `D01`: the long spans parted. `C02`: the cable car hangs by one arm. `C03`: three of the five strands snapped. `D02`: the first string of insulators came down on the third. `D03`: the pylon broke in the middle. `E01`: the mast snapped, and the piece between is caught slantwise |
| East Wall, foot | `A02`: a downpipe burst and three gutters came down. `A03`: the lower hall has flooded and the floor over it gave way, so salamanders live there now. `A04`: the lift is jammed on its corner, over water. `B01`: a storm blew the signal mast over, and it lies against the steps |
| East Wall, middle | `C06`, the ring: it lost its hanger and dropped twenty tiles, until it caught between the walkway and the cable to the Canopy. The way to the Canopy is over the top of it now, and its hub lies loose inside. `C05`: the aqueduct split in the middle. `C01`: the channel snapped and its roof slid along it. `C02`: the cistern came down on a gutter. `C03`: the switch room is under water with the coils still live |
| East Wall, top | `D01`: the hood is in the basin under it. `D02`: the tank fell into the bowl below. `D03`: a cylinder dropped and the sump came up. `D04`: the reservoir leaks, its hopper is on the bottom, and a baffle leans on the island. `E01`: the biggest vent broke off. `E02`: one dish landed in the gap, which makes it easier to cross, and another tipped over |
| East spire | `E04`, the great dish: it tipped until its rim caught under the cabin, and the horn is in the bottom of it. `E01`: two of the fins lean on their neighbours. `E02`: the top plate slid down the mast. `E05`: one side of the chimney is open. `E06`: one lens ring rolled off and one broke in half. `E07`: people have built lofts in the listening hall |

**The two sides fail differently.** The west rusted and dropped what it was holding. The east was built to shed water, and water got into it: burst pipes, flooded halls, and masts and dishes blown over by storms. Lantern's tower still sends, so `E03` and the lamp in `T02` are as they were.

**Long jumps for a well-fed Heir.** In the real game his running jump clears 4.7 tiles on the level when he is empty, 6.5 at half and 8.3 when full. Three of the Canopy's rooms have a gap made for that: the gangway over the net in `DCAN_B02`, the roof of the cable car in `DCAN_C02`, and out of the nest in `DCAN_B01`. **They only ever save time.** There is always a slower way below, because a hungry Heir must never be stuck.

They have the ending `down`, as in `DWWL_C06DOWN`, and are written next to the room they replace in `tools/RoomBuilder`.

If the sluice was left open, `GATE_DGUT_DSLU` has burst as well, whichever tower it was.

- **Cold** uses the game's own body cold, room by room, so it needs Downpour or The Watcher. Without either, it rains in those rooms instead. Going by the game's own sums, staying in the open from the moment he wakes makes the Heir numb after about 6 minutes in the west future and 4 in the east. Once the day is over, the cold kills in about 3½ minutes and 2¼. Lanterns, shelters, gates and anywhere underground warm him up. Creatures that live there are used to it and never freeze.
- **Changed rooms** use the game's `REPLACEROOM`, which keeps the room's name. Old spears and dens still count, but both versions need the same size and pipes. `check_rooms.py` checks that.
- **The Middens** follow how the Forebear last stood with the scavengers there. At 0.25 or more they are a town, with half as many scavengers again and lanterns all over the camp. At -0.25 or less they are a ruin, with fewer scavengers, no lanterns and a crossed-out blue slugcat painted in the camp and at the toll. In between, one lantern still burns.
- **Lizards:** green and pink ones are a third slower in the cold. Strawberry lizards have moved into `DMID_A02` and `DWWL_A01`.

**Fixed on the way:** rain couldn't kill anyone in the open, in any region, since 0.4.0. The rooms asked for a strength of 0.5, and the game only kills above that. They now use 1, as the game's own rooms do.

To test. `downstream_future` in Dev Console shows the weather, the failed gates and how cold the Heir is:

- [x] Rain kills at the end of a cycle, for both slugcats
- [x] Snow lies in the Middens and on the West Wall for the Heir, thicker after an east ending, and looks right
- [x] The cold is a worry but not a wall: he can cross the Middens in one day, and lanterns help
- [x] After an east ending, the wall gate opens for anyone, with sparks, and leads to the right place
- [x] The rooms under the fallen wall can be crossed both ways
- [x] With the sluice left open, the Sluiceworks gate has burst
- [x] `downstream_middens town`, `camp` and `ruin` each look different in `DMID_A04`
- [x] With Downpour and The Watcher both off, nothing breaks and it rains

**Pass:** the Heir can reach the Rootdeep with every mix of tower and sluice, and both futures feel about as hard as Survivor.

### 11. Remaining gear and new creatures
Each of these can be built and tested alone. Started in 0.11.0, before the rest of milestones 6 to 10. The resin and the rimecoat were played in sessions 2 and 3, and passed. The drift cell, the sailback and the linewalker have only been tried in the real game by a script (`tools/playtest`).

- [x] Cling resin
- [x] Drift cell
- [x] Rimecoat
- [x] Sailback
- [x] Linewalker

**Cling resin** is a lump of amber with three uses. Thrown while he is in the air against a wall, it sticks him there for five seconds. Jump leaps about four tiles straight up, jump and away kicks off, and down lets go. On the ground it is only tossed. Every grip leaves a mark, and for the Heir those marks have set hard into handholds he can hang from. The 30 newest in each region are kept. It lies in `DGUT_B04`, `DGUT_A09`, `DMID_B02`, `DEWL_A02`, `DEWL_B01` and `DSLU_A03`, always on solid ground near a bare wall, with another way round.

**The drift cell** is a small lit cell out of the towers' machinery, for the Forebear only. Throw it when it is full to light it. For the next eight seconds, whoever holds it has about an eighth of his weight: a jump goes about four times as high, and he sinks slowly. Nothing puts it out early, not even dropping it, and for the last second and a half it flickers. There is a limit to how fast he floats, up or down. So a whole charge is worth two screens at the very most, by kicking off walls without a pause, and lighting it in the middle of a fall takes ten tiles or more to help. An empty one is only tossed. It fills up in a minute and a half, but only above the clouds, in the same rooms where the cycle timer is empty, and only with nothing but sky over it. How full it is lasts through sleep. There are four, and one that has been taken doesn't come back: `DWWL_E03`, `DEWL_E03`, and the cabins at the end of `DSPR_W04` and `DSPR_E04`. They burned out long before the Heir, so he finds none, not even in a stash.

**The rimecoat** is a pale lizard, only in the Heir's cold rooms, and only with Downpour or The Watcher. It digs into flat snow until only its breath shows. Walking within about five tiles sets it off: the snow shakes for a third of a second, then it lunges. Creeping past, standing still or jumping over it is safe. After a chase it finds somewhere new to lie. One lives in `DMID_B01`, or two after an east ending.

**The linewalker** is a small body on six long legs, in both eras of the Cable Canopy. It lives in one room and eats the lines there, one at a time, for 25 seconds each. It takes no notice of a slugcat beside it. If he gets on the line it is eating, it stiffens for two thirds of a second, with a rustle and wide bright eyes, and then runs along it at him. If it catches him it holds on for half a second, long enough to stab it, and throws him off, which is deadly over a drop. Letting go in time is always enough. A rope he has hung comes before anything else. It reels the rope in and the rope is gone for good, so the Heir won't have it either. With him on the rope, the whole of it shudders, and he is hauled up faster than he can climb down. A rope the Forebear left is too tough for it. Two spears kill it, and a hit from one makes it come for whoever threw it. One lives in each of `DCAN_A02`, `B04`, `C02` and `D03`, or `A02`, `B02` and `D03` for the Heir, none of which needs a rope to get through.

**The sailback** is a broad glider, like a ray made of dry leaf, which lives where the air rises. It circles up an updraft, glides down past a ledge, and goes on to the next updraft. It never touches anyone, and nothing hunts it. Press up as it passes to get on its back, the same as any vine, and jump to get off. It turns if he leans, and leaves an updraft early for a ledge on that side. With him on it, it rises at less than half the speed of a sail seed, and away from an updraft it sinks. After eight and a half seconds it shudders for nearly two more, and then rolls over. It won't take anyone again for 22 seconds, or after being hit. The most one ride could ever lift him is 62 tiles, if it never left the updraft. Two live in `DEWL_A02` and two in `DEWL_C06`, with one each in `DWWL_B01` and `DWWL_D02`. The Heir has one each in the first two. All of them can be climbed without one.

To test:

- [x] Resin is found and worked out without being told, and reaching the top of a bare wall with it feels good
- [x] The Heir notices an old handhold and uses it
- [x] Two resins in two hands can be used one after the other
- [x] The breath is seen in time, and being caught feels fair
- [x] A rimecoat can be crept past, and one hit with a rock comes out
- [ ] The linewalker is seen to be harmless until he touches its line, and why it turned on him is clear
- [ ] Losing a rope to one is annoying but never leaves anyone stuck
- [ ] Someone finds out by themselves that a sailback can be ridden, and the shudder is understood in time
- [ ] It is clear why a drift cell is dark, and what fills it, and it doesn't make ropes and sails pointless

**Pass:** testers use or notice each one without being told what it does. Drop any that don't earn their place.

### 12. Art, sound and story
Started in 0.12.0 with sound. The background sounds and danger music were heard in sessions 2 to 5, and passed. Later regions' sounds have only been checked by a script.

- [x] Background sounds and danger music for the first six regions, in both eras. The rules are in `tools/RoomBuilder/Sounds.cs`
- [ ] Final art and palettes for each region, in both eras
- [x] Songs that play on reaching a new region, all the game's own. They are listed in `src/Screens/ArrivalSongs.cs`. The user said on December 26 that the songs are good
- [x] Opening, tower and ending scenes, built on December 26, 2026. A script watched each one in the real game, and you approved the pictures and the songs
- [x] The credits after the Heir's ending open on "Rain World Downstream". Built on December 26, 2026, and seen in the real game by a script
- [x] A picture and a description for the Workshop page, and a README for GitHub, on December 26, 2026
- [x] The zoomable map online, at meloons.xyz/downstream, since December 26, 2026

**The pictures for the scenes,** 19 in all, are painted with code at the user's request, straight into layers. `lamp.py`, `ending.py`, `forebear.py` and `heir.py` in `tools/story_art` have one scene each. `cats.py` has the two slugcats, and the tools they share are in `brush.py` and `places.py`. They were painted again on December 26, 2026, in the style of the game's own intro and ending. The user can replace any of them with one of their own. `scene.py` turns them into slideshows for SlugBase, in `mod/slugbase/slideshows`. For every one:

- 16:9, at least 1366 x 768, with no text.
- The character, the foreground and the background clearly apart, so it can be cut into layers.
- The user's two menu pictures show how both slugcats look, and are the ones to match, **proportions included**. The measurements are at the top of `cats.py`. The user asked for thick arms that don't reach too far, and for tails shorter than in the menu art. The Forebear is slate blue, with a scarf of pale old rope, dark hands and a tail that darkens to the tip. The Heir is orange, with longer fur that fades to black at the tail.
- A different expression for the slugcats in every picture, at the user's request.
- **Never draw the key's symbols so they can be read.** They are different in every history. Leave five plain round patches instead.
- Nothing that is only true of one tower, such as which of the two iterators has fallen. One set does for both endings.

All four are built, spare pictures included. A scene still works without the ones marked *spare*.

**The Forebear's opening,** when his campaign starts:

1. **Home.** Green water gardens under an open sky, with great stone bowls spilling into each other. He sits outside the round front door of his burrow. He has no scarf yet.
2. **The flood.** Dark, in heavy rain. Brown water comes down over the terraces, and he clings to a fraying rope.
3. **Under.** *Spare.* Blue-black water. He tumbles through it, small, among broken things, with the rope still in his hand and pale light far above.
4. **The heaps.** Grey morning. He lies on a hill of rubbish below the pipe that threw him out, with the rope wound round his neck. That is where the scarf comes from.
5. **Up.** From low down behind him. He looks up between two walls so tall that their tops are lost in cloud, one on each side.

**The tower scene,** built on December 25, 2026. It plays when the Forebear lights the lamp, between the fade and the menu, and takes about 47 seconds. The pause button skips it. The lamp is a small diamond on a thin post, warm yellow when lit:

1. **Arrival.** Wide, cold and blue. He stands small at the top of the tower, seen from behind, beside the dark lamp. Clouds lie below like a sea.
2. **The light.** Close. The lamp has just caught, and warm light falls on his face.
3. **The answer.** Very wide. The lamp shines on one side, and far off across the clouds a second light answers from the other tower. It is mirrored for the east.
4. **Rest.** *Spare.* He lies curled up under the lit lamp, with the loose end of his scarf in the wind and a coil of rope and a spear beside him.
5. **Centuries later.** The same view as the fourth. The lamp is out, there is frost on everything, and only a piece of his scarf is left on the post. The Heir stands there, small and orange, looking up at it.

**The Heir's opening,** when his campaign starts. The user wants the old painting on the wall in the second picture kept to the same design, flakes and all:

1. **The quarters.** A small room high in the tower, with two lanterns and rows of bunks. All of them are empty but his, and there is frost on the window. He is curled up asleep, his fur a dull rust, because he is hungry.
2. **The painting.** He holds a lantern up to a wall. On it, in old paint, is a slate blue slugcat in a scarf, climbing, with five round patches beside him too dark to make out.
3. **The edge.** *Spare.* He stands at the end of a broken beam in the wind, with nothing but cloud below him.
4. **Down.** He slides down a long pole into pink cloud, with his arms round it, going out of the picture at the bottom.

**The Heir's ending,** after the two meet in `DROT_E01`, between the white and the credits:

1. **Found.** Very dark, with one light. The two sit facing each other at the bottom of the shaft, small, with five dim round lights going up the wall above them.
2. **The scarf.** Close and warm. The Forebear puts the loose end of his scarf round the Heir.
3. **The way they came.** *Spare.* Very wide, the whole world from the side, from the clouds to the deep. Ropes, spears and small lights mark one line all the way through it.
4. **Letting go.** Their outlines come apart into blue and orange sparks, which mix as they drift up into gold.
5. **The lamp.** The top of the tower again, with nobody there and the scrap of scarf still on the post. The lamp is lit.

- [x] Campaign menu art for both slugcats, supplied by the user on December 25, 2026, and the Heir ascended after his ending
- [ ] Final balance pass, then the first public release, on the Steam Workshop. On December 26, 2026 you got the mod ready for an earlier upload, with its new id and author. The game makes a first upload unlisted, so only people with the link can see it

Each kind of place has a voice that stays the same for the Heir, and a second sound over it that shows the future: winter hum and near silence in the west, howling wind and far thunder in the east. Danger music is borrowed from the game: Garbage Wastes for the Gutterlands, Farm Arrays for the Middens, Industrial Complex for the Sluiceworks, Five Pebbles for the Rootdeep, Sky Islands for the West Wall, Chimney Canopy for the East Wall and Outskirts for the Cable Canopy.

To test:

- [x] Each region's danger music suits it
- [x] The Heir can still hear each place's own voice under the wind and thunder

**Pass:** testers recognise a place from the first era when they reach it in the second.

### Later
- [ ] The insides of Still Water and Lantern
- [ ] Lantern's pearl errand, which needs Still Water's wreck

## Playtest checklist

Every open test from the milestones above, in the order that takes the fewest runs. Sessions 2 to 5 are two full playthroughs, west then east. The tag at the end of each line says which milestone it comes from.

Tick a test here once it has been seen working in the game, then tick the matching one under its milestone. #13 and #35, #36 and #57, and #37 and #43 are each two halves of one test, so tick the milestone once both halves pass. Tests marked *(setup)* and *(extra)* are only listed here.

### Session 1: History
Back up the save folder first. Use a spare save slot, with Dev Console on. `downstream_history` shows what is recorded, locked and inherited.

- [x] **1.** Forebear: stick a spear in a wall, then die. It is not recorded *(M3)*
- [x] **2.** Stick a spear in a wall, then quit mid-cycle and reload. It is not recorded *(M3)*
- [x] **3.** Stick a spear in a wall, sleep, then pull it out. It is forgotten *(M3)*
- [x] **4.** Place a spear and sleep starving, then die next cycle: it is not recorded. Do it again but survive the next cycle: it is *(M3)*
- [x] **5.** Hang a rope and sleep, then hang another and die. The first is still there and the second is gone *(M4)*
- [x] **6.** Record a spear, run `downstream_forebear finished west` and start the Heir. Then reset the Forebear's save. The Heir keeps his poles *(M3)*
- [x] **7.** Finish a second Forebear with a spear somewhere else. The same Heir keeps his old poles, and a restarted Heir gets the new ones *(M3)*
- [x] **8.** Heir: sleep starving, then fill the meter with `food 1`. Grey fur and 1.27× at most until it is full, then 1.75× *(M2)*

### Session 2: West Forebear
Use a different, empty save slot. Start a new Forebear, avoid commands that change the game, and keep the scavengers friendly.

- [x] **9.** Before lighting the west lamp, leave a stash in a Gutterlands shelter, an emptied lizard den, a rope and a resin mark. Note where they are, and don't touch the sluice *(setup)*
- [x] **10.** Every pipe and the gate lead where they should, and both of milestone 5's shelters work *(M5)*
- [x] **11.** Reach the gatehouse, `DGUT_C01`, over the heaps and then under them. Its gate leads west into the Middens *(M5b)*
- [x] **12.** Use the resin in `DGUT_B04` on a bare wall. It explains itself, and reaching the top feels good. Best judged by someone new to the mod *(M11)*
- [x] **13.** Stay in the open in the Gutterlands past the end of a cycle. The rain kills the Forebear *(M10)*
- [x] **14.** Use both Middens gates both ways. The Gutterlands one asks for 2 going in and 1 coming back, and the West Wall one for 3 and 2. The way on is to the left *(M6)*
- [x] **15.** The in-game map shows the same karma for them *(M6)*
- [x] **16.** Scavengers get about on the Middens scaffolding without getting stuck *(M6)*
- [x] **17.** Hold two resins and use one after the other. Both work *(M11)*
- [x] **18.** The merchant in `DMID_D01` trades. The toll stops him until he pays *(M6)*
- [x] **19.** Detour from `DMID_C03` to the deep gate, `DROT_C01`, and enter the right five symbols from `downstream_key`. It never opens for the Forebear *(M7)*
- [x] **20.** The colours change gradually from the start to the wall *(M6)*
- [x] **21.** Each region's danger music suits it. Check the Sluiceworks and East Wall in session 4 *(M12)*
- [x] **22.** The small updraft at the foot of the wall teaches the sail seed. Best judged by someone new to the mod *(M5)*
- [ ] **23.** `exceptionLog.txt` has no errors from Downstream. Skipped for session 2. Check again after every later session *(extra)*

### Session 3: West Heir
Same slot, with Downpour or The Watcher on. Write down the lamp's five symbols as it flashes. After the Middens, detour to the Gutterlands, then go back for the Rootdeep.

- [x] **24.** Light the west lamp. The Heir is unlocked and starts in the tower *(M5)*
- [x] **25.** It is the west tower, `DWWL_T01`, a stand-in that `DSPR_T01` has since replaced *(M9)*
- [x] **26.** The lamp repeats five symbols, and the painting in the tower shows the same five *(M7)*
- [x] **27.** Check his starting karma, then get through his first gate without commands. It asks for 3, and the spire gate that should cost 1 isn't built yet. He can get there without starving on the wall *(extra)*
- [x] **28.** The Forebear's rope is a leafy vine in the same place *(M4)*
- [x] **29.** The Forebear's resin mark is a hard handhold. He notices it and can hang from it *(M11)*
- [x] **30.** In `DMID_B01`, the rimecoat's breath is seen in time, and being caught feels fair *(M11)*
- [x] **31.** It can be crept past, and comes out when hit with a rock *(M11)*
- [x] **32.** Cross the Middens in the cold in one day. The cold is a worry but not a wall, and lanterns help. Repeat in session 5, where it is colder *(M10)*
- [x] **33.** He finds the stash once, and not again after sleeping *(M5)*
- [x] **34.** The emptied den holds egg bugs and a centipede *(M5)*
- [x] **35.** Stay in the open in the Gutterlands past the end of a cycle. The rain kills the Heir *(M10)*
- [x] **36.** The low road, `DGUT_A05` and `A09`, is dry, because the sluice was left shut *(M8)*
- [x] **37.** The Sluiceworks gate asks the Heir for 1 going in and 2 coming back *(M8)*
- [x] **38.** The worn paintings in `DMID_B03`, `DMID_A05` and `DROT_A02` agree with the key *(M7)*
- [x] **39.** The gates asked for 3 into the Middens, 2 into the Gutterlands and 1 into the Rootdeep *(M7)*
- [x] **40.** Choose three wrong sets at the deep gate. The chamber floods, and there is time to swim out *(M7)*
- [x] **41.** It stays flooded until the next cycle, and then the right five open it *(M7)*
- [x] **42.** Go through to `DROT_E01`. The credits play, and his save shows as finished *(M7)*

### Session 4: East Forebear
Same slot. Restart the Forebear and head east through the Sluiceworks.

- [x] **43.** The Sluiceworks gate asks the Forebear for 3 going in and 1 coming back *(M8)*
- [x] **44.** Turn the wheel on the dam, `DSLU_B01`. The gate rises and the dam's water goes down *(M8)*
- [x] **45.** Turn it back. The usual water returns *(M8)*
- [x] **46.** Turn it, then die before sleeping. The sluice is back as it was *(M8)*
- [x] **47.** Open it again and sleep. The Gutterlands' low road is flooded and can still be crossed *(M8)*
- [x] **48.** Leave the sluice open, and kill several scavengers in one region. Note which *(setup)*
- [x] **49.** The East Wall gate asks for 3 going in and 2 coming back *(M9)*
- [x] **50.** In `DEWL_A02`, a sail can change from the first updraft to the second *(M9)*
- [x] **51.** In `DEWL_B01`, a sail from the top of the mast reaches the second or third step *(M9)*
- [x] **52.** The outside and inside routes both work, and it is clear which rooms need gear *(M9)*
- [x] **53.** The east lamp flashes the key, and `downstream_history` shows an east ending *(M9)*

### Session 5: East Heir
Same slot, with Downpour or The Watcher on. **Restart the Heir from the campaign menu first,** or he keeps the west history.

- [x] **54.** He starts in the east tower, in a wetter, greener world, with the same key on the wall *(M9)*
- [x] **55.** Each place's own sound can still be heard under the wind and thunder *(M12)*
- [x] **56.** The gate from the Sluiceworks to the Gutterlands has burst *(M10)*
- [x] **57.** The low road, `DGUT_A05` and `A09`, is flooded *(M8)*
- [x] **58.** Scavengers are hostile in the region where the Forebear killed them *(M5)*
- [x] **59.** `DMID_B01` and `DMID_A06`, under the fallen wall, can be crossed both ways *(M10)*
- [x] **60.** The gate between the Middens and the West Wall opens for anyone, with sparks, and leads to the right place *(M10)*
- [x] **61.** Snow in the Middens and on the West Wall looks right, and is thicker than in session 3. Take screenshots in both *(M10)*
- [x] **62.** Go on to the deep gate and finish again. No flood, fallen wall or burst gate blocks the way *(extra)*

### Session 6: Quick checks
Use the spare slot from session 1. Commands are fine here. The last four are in Outskirts, where the campaigns no longer start, so they need another way in, such as a room warp.

- [x] **63.** `downstream_middens town`, `camp` and `ruin` each look different in `DMID_A04` *(M10)*
- [x] **64.** Turn off Downpour and The Watcher, and restart the game. Play the Heir in the Middens until the cycle ends. Nothing breaks, and it rains *(M10)*
- [x] **65.** `SU_C04` looks colder after `finished west`, and greener and wetter after `finished east` *(M3)*
- [x] **66.** In `SU_WALLTEST`, both ways up work: ropes through the gaps, and sails in the updrafts *(M4)*
- [x] **67.** Gliding down, diving and landing there feel right *(M4)*
- [x] **68.** Its pipe leads back to `SU_C04` *(M4)*

### Session 7: The new West Wall
Added on December 24, 2026, for the 19 new rooms. Use a spare slot, and climb it as the Forebear, then go down as the west Heir. `downstream_forebear finished west` skips ahead to him.

- [ ] **69.** From `DWWL_A01`, go inside by the door at the foot, and climb to `D04` without gear. Every pipe leads where it should, and it is harder than going outside *(M6)*
- [ ] **70.** Climb `C02` with ropes, then with a sail in its two updrafts. What lies about there is enough *(M6)*
- [ ] **71.** The same for `D02` and `E01`. `E01` is the only way up, so nobody should be stuck below it without gear for good *(M6)*
- [ ] **72.** Vultures make the outside dangerous but not hopeless, and the red lizard in `D04` can be got past *(M6)*
- [ ] **73.** The orb, `C06`, can be reached through the wall and left without gear, but not reached from the ledge at the bottom door even with it. Falling off kills, and its yellow lizards make it a risk worth thinking about *(M6)*
- [ ] **74.** From `D05` upward there are clouds in the distance, and in the Crown they are below. They look right *(M6)*
- [ ] **75.** Stay in the open in `E02` past the end of a cycle. No rain falls *(M6)*
- [ ] **76.** West Heir: go from `DSPR_T01` to the Middens gate on foot. Every fall is one he can see or survive *(M6)*
- [ ] **77.** He can reach 3 karma for that gate without starving *(M6)*
- [ ] **78.** The three shelters are far enough apart to be hard, but fair *(M6)*
- [ ] **79.** `exceptionLog.txt` has no errors from Downstream *(extra)*

### Session 8: The new East Wall
Added on December 24, 2026, for the 14 new rooms. Use a spare slot, and climb it as the Forebear, then go down as the east Heir. `downstream_forebear finished east` skips ahead to him.

- [ ] **80.** From `DEWL_C01`, go inside and climb to `D04` without gear. Every pipe leads where it should, and it is harder than going outside *(M9)*
- [ ] **81.** The coils kill at a touch, look live, and are easy to see before they matter *(M9)*
- [ ] **82.** Jumps and falls in the weak gravity of `C04`, `D03` and `E03` feel right, and every fall is one that can be steered *(M9)*
- [ ] **83.** Climb `C02` by its updrafts alone, then with ropes. What lies about there is enough *(M9)*
- [ ] **84.** The same for `D02` and `E01`. `E01` is the only way up, so nobody should be stuck below it without gear for good *(M9)*
- [ ] **85.** The ring, `C06`, can be flown up through and also crossed on foot from the walkway. The fallen piece can be climbed down to and back *(M9)*
- [ ] **86.** Water falls off the weir, the gutters and the spouts, and looks right *(M9)*
- [ ] **87.** From `D01` upward the clouds look right, and no rain falls in `E02` *(M9)*
- [ ] **88.** East Heir: go from `DSPR_T02` to the Sluiceworks gate on foot. Every fall is one he can see or survive *(M9)*
- [ ] **89.** The three shelters are far enough apart to be hard, but fair *(M9)*
- [ ] **90.** `exceptionLog.txt` has no errors from Downstream *(extra)*

### Session 9: The Twin Spires
Added on December 24, 2026. Carry on up from sessions 7 and 8, or go to either gate with Dev Console.

- [ ] **91.** The gate at `DWWL_E02` asks the Forebear for 4 going up and 1 coming back, and so does the one at `DEWL_E02`. The Heir needs 1 either way *(M6, M9)*
- [ ] **92.** West spire: climb inside, by `W03` and `W06`, without gear. Every pipe leads where it should, and it is harder than going outside *(M6)*
- [ ] **93.** Climb `W02` and `W05` with ropes. What lies about there is enough, and nobody is stuck in either for good *(M6)*
- [ ] **94.** The bells in `W04` can be climbed up through, and look like bells *(M6)*
- [ ] **95.** East spire: climb inside, by `E03` and `E06`, without gear. The coils are easy to see before they matter *(M9)*
- [ ] **96.** Climb `E02` and `E05` on their updrafts. Missing one in `E05` kills, and that feels fair *(M9)*
- [ ] **97.** The great dish, `E04`, can be crossed and climbed on foot, by the mast through the middle *(M9)*
- [ ] **98.** Light the lamp in `T01`, and in another slot the one in `T02`. Each saves that side's history, flashes the key through twice, then ends his story, shows five pictures with music, and opens the menu on the Heir. Walking off ends it sooner, and dying beside it doesn't end it *(M6, M9, M12)*
- [ ] **99.** The Heir wakes on the porch of the tower that was lit, under the painted key, with a lantern beside him *(M6, M9)*
- [ ] **100.** He gets from the top down to the wall on foot, and through the gate at karma 1 *(M6, M9)*
- [ ] **101.** The clouds are below in every open room, the two spires look nothing alike, and no rain falls *(M6, M9)*
- [ ] **102.** `exceptionLog.txt` has no errors from Downstream *(extra)*

### Session 10: The Cable Canopy
Added on December 24, 2026. Use a spare slot, and go up from `DGUT_B02` as the Forebear. For the Heir, `downstream_forebear finished west` or `finished east` skips ahead to him.

- [ ] **103.** The gate over `DGUT_B02` asks the Forebear for 5 going up and 2 coming back, and so does the one over `DMID_B02`. The Heir needs 4 to go down by either and 1 to go up *(M9)*
- [ ] **104.** The gates at `DCAN_C04` and `DCAN_D04` ask the Forebear for 3 both ways, and the Heir for 2. They come out in the orb, `DWWL_C06`, and the ring, `DEWL_C06` *(M9)*
- [ ] **105.** From `A01`, get to either wall without gear. Every pipe leads where it should *(M9)*
- [ ] **106.** Both walls can be seen from the arms of `X01`, and it is clear which way each one is *(M9)*
- [ ] **107.** The inside ways, `A05` and `B03`, are harder than the outside ones *(M9)*
- [ ] **108.** Yellow lizard packs in `A03`, `B02`, `C02` and `D03`, and the vultures over the open cables, are dangerous but fair *(M9)*
- [ ] **109.** Climb `E01` with ropes. What lies about there is enough, and nobody is stuck in it for good *(M9)*
- [ ] **110.** Every fall that kills looks like one, and no hole comes as a surprise *(M9)*
- [ ] **111.** As the Heir, `C01` and `D01` have fallen in, and can still be crossed both ways *(M9, M10)*
- [ ] **112.** After `finished west`, the gate at `DCAN_C04` is open with sparks and no karma needed. After `finished east` it works *(M10)*
- [ ] **113.** The three shelters are far enough apart to be hard, but fair *(M9)*
- [ ] **114.** `exceptionLog.txt` has no errors from Downstream *(extra)*

### Session 11: The rest of the Middens
Added on December 24, 2026. Use a spare slot, and start from `DMID_A01`.

- [ ] **115.** Go over the top as the Forebear, from `E08` to `H07`, without gear. Every pipe leads where it should *(M6)*
- [ ] **116.** Go underneath, from `F01` to `G05`, without gear. Every pipe leads where it should *(M6)*
- [ ] **117.** Miros birds turn up in `G01` and `G02`, come and go by the open tunnel ends, and can be got past through the trenches *(M6)*
- [ ] **118.** Nobody gets stuck in `G01`, `G02` or `F07`, the clock tower, for good *(M6)*
- [ ] **119.** The digger in `E06`, the crane in `H02` and the clock in `F07` look like what they are *(M6)*
- [ ] **120.** The colours still change gradually from `A01` to `A06`, over the top and underneath *(M6)*
- [ ] **121.** No hole comes as a surprise, and the falls that kill, either side of `H05`, look like it *(M6)*
- [ ] **122.** The six shelters are far enough apart to be hard, but fair *(M6)*
- [ ] **123.** As the east Heir, the crane in `H02` and the heaps in `H07` have fallen, and both rooms can still be crossed *(M6, M10)*
- [ ] **124.** As either Heir there are no Miros birds here, and other things have the halls *(M6, M10)*
- [ ] **125.** `exceptionLog.txt` has no errors from Downstream *(extra)*

### Session 12: The rest of the Gutterlands
Added on December 24, 2026. Use a spare slot, and go west from the start to `DGUT_C01`.

- [ ] **126.** Go over the terraces, from `D01` to `D08`, without gear. Every pipe leads where it should *(M5b)*
- [ ] **127.** Go through the cisterns and down to the marsh, from `F01` to `G04`, without gear. Every pipe leads where it should *(M5b)*
- [ ] **128.** Come back through the storm drains, from `G07` to `E01`, without gear. Every pipe leads where it should *(M5b)*
- [ ] **129.** The gate past `E08` asks for 1 both ways, for both slugcats, and comes out in `DROT_A03` *(M7)*
- [ ] **130.** The aqueduct, the bowls, the ball, the fallen tower, the wheel and the dead tree look like what they are *(M5b)*
- [ ] **131.** `D07` reads as somebody's home, and as somewhere the water went through *(M5b)*
- [ ] **132.** Open the great sluice and sleep. The marsh and the main drain have flooded, and can still be crossed. As the Heir with it shut, they are dry *(M8)*
- [ ] **133.** No hole comes as a surprise, and nobody gets stuck in `E01`, `F05` or `G04` for good *(M5b)*
- [ ] **134.** The four shelters are far enough apart to be hard, but fair *(M5b)*
- [ ] **135.** Each part's name shows as its view does: the terraces at `D02`, the drains at `E02`, the cisterns at `F02` or `F03`, the marsh at `G01` *(M5b)*
- [ ] **136.** The names of both walls, the Cable Canopy, the Sluiceworks and the Rootdeep wait for the right moment, and none feels missing *(M6, M7, M8, M9)*
- [ ] **137.** `DCAN_C02` can be crossed through the struts, and the way through is easy to see *(M6)*
- [ ] **138.** In `DCAN_C03` and other rooms with more than one screen, the picture moves on before the slugcat is out of sight *(extra)*
- [ ] **139.** `DWWL_E01` and `DWWL_E03` can be climbed, the right side of `E01` near the top can be reached, and there are enough tether spools *(M6)*
- [ ] **140.** Poles are solid, unbroken lines everywhere *(extra)*
- [ ] **141.** The map of the Twin Spires fills in as rooms are visited *(extra)*
- [ ] **142.** Loose rocks and spears lie about in every region, about as many as in the original game, and none are stuck in a wall *(extra)*
- [ ] **143.** After `downstream_middens ruin`, the scavengers' graffiti of a blue slugcat with a spear, crossed out in red, is on the back wall of `DMID_A04`, `DMID_A06`, `DMID_E07` and `DMID_F08`, with pixels the same size as the wall's *(M10)*
- [ ] **144.** `exceptionLog.txt` has no errors from Downstream *(extra)*

### Session 13: The rest of the Sluiceworks
Use a spare slot, and go east from the start to `DSLU_A01`.

- [ ] **145.** Go over the Flight, from `A03` to `D01`, without gear. Every pipe leads where it should *(M8)*
- [ ] **146.** Go down through the Pump Halls, from `F01` to `G05`, both ways round, without gear *(M8)*
- [ ] **147.** Go down through the Deeps, from `C01` to `H01`, without gear. No dive is longer than his breath without somewhere to come up *(M8)*
- [ ] **148.** Go along the Tailrace to the gate past `H06`. It asks for 1 both ways, for both slugcats, and comes out in the roof of `DROT_B01` *(M7, M8)*
- [ ] **149.** The ship, the boat lift, the swing bridge, the screws, the beam engine and the bell look like what they are *(M8)*
- [ ] **150.** Open the great sluice and sleep, then go through each part again. Everything is flooded, and can still be crossed. As the Heir with it shut, all but `G04` is dry *(M8)*
- [ ] **151.** The four shelters are far enough apart to be hard, but fair *(M8)*
- [ ] **152.** Each part's name shows as its view does: the Flight at `E02`, the Pump Halls at `F02`, the Deeps at `G02` or `G03`, the Tailrace at `H01` *(M8)*
- [ ] **153.** `exceptionLog.txt` has no errors from Downstream *(extra)*

### Session 14: The rest of the Rootdeep
Use a spare slot, and go in from `DMID_C03`.

- [ ] **154.** Go the dry way from `A01` to the deep gate without gear. Every pipe leads where it should *(M7)*
- [ ] **155.** Go the wet way from `A01` to the deep gate without gear. The lake can be crossed over the top and along the bottom *(M7)*
- [ ] **156.** Go down through the roots, from `D01` to `F03` and out over the lake *(M7)*
- [ ] **157.** The trains, the boring machine, the hollow root, the bones on the shore, the long steps and the weights look like what they are *(M7)*
- [ ] **158.** The Black Lake and The Buried Temple show their names as they open out *(M7)*
- [ ] **159.** As the Heir, go from `S01` to the gate with every cycle's rain against you. It is hard, but fair *(M7)*
- [ ] **160.** Three wrong tries at the gate still flood only its own chamber, and there is time to swim out both ways *(M7)*
- [ ] **161.** Past the gate, in `E01`: the fall is slow and safe, the five symbols of his key light one after another, and the sound dies away *(M7)*
- [ ] **162.** The one waiting at the bottom gets up when the Heir comes near. Reaching him turns the screen white, then the credits play and the save shows as finished *(M7)*
- [ ] **163.** `exceptionLog.txt` has no errors from Downstream *(extra)*
- [ ] **172.** It is dark everywhere, but ledges, drops and pipes can still be made out, under water too *(M7)*

### Session 15: The linewalker
Added on December 25, 2026. Use a spare slot, go up from `DGUT_B02` as the Forebear and look in `DCAN_A02`, where there is ground under it. `downstream_give rope` gives you a rope.

- [ ] **164.** It walks about, climbs and eats, and does nothing to someone standing or climbing beside it *(M11)*
- [ ] **165.** Climb the pole it is eating. The warning is seen and heard, and there is time to let go *(M11)*
- [ ] **166.** Stay on. It catches him, and throws him off. Stabbing it while it holds him gets him free *(M11)*
- [ ] **167.** Hang a rope in its room. It comes and eats it, and the rope is still gone after sleeping *(M11)*
- [ ] **168.** Hang from the rope while it eats. It shudders, then goes up faster than he can climb down, and dropping off works *(M11)*
- [ ] **169.** It sits in the way in `B04`, `C02` and `D03` often enough to matter, but waiting it out or going round always works *(M9, M11)*
- [ ] **170.** As the Heir, the ropes the Forebear left are not eaten *(M11)*
- [ ] **171.** `exceptionLog.txt` has no errors from Downstream *(extra)*

### Session 16: The sailback
Added on December 25, 2026. Use a spare slot, go up the East Wall as the Forebear and look in `DEWL_A02`, which has a long floor for one to pass over.

- [ ] **173.** It goes round and round up the updraft, and passes close over ledges often enough to be worth waiting for *(M11)*
- [ ] **174.** Get on one from a ledge, by jumping and pressing up. It is hard to time, but fair *(M11)*
- [ ] **175.** Lean left and right on its back. It turns, and which way it will go can be judged *(M11)*
- [ ] **176.** Jump off onto a ledge *(M11)*
- [ ] **177.** Stay on. The shudder is seen and heard, with time to get off before it rolls *(M11)*
- [ ] **178.** Hit one. It flees, and won't let anyone on for a while *(M11)*
- [ ] **179.** Riding one is a help now and then, and never the easy way up a wall *(M9, M11)*
- [ ] **180.** As the Forebear, with Remix on, hold the map button in either Twin Spire and at the top of a wall. The cycle timer is a ring of empty circles, and it is normal again lower down *(extra)*
- [ ] **181.** `exceptionLog.txt` has no errors from Downstream *(extra)*

### Session 17: The drift cell
Added on December 25, 2026. As the Forebear, look in the corner past the way out at the top of `DWWL_E03`, or use `downstream_give cell` in `DWWL_E02`, which has both sky and roof.

- [ ] **182.** Throw it, then jump. He floats, and it feels good to steer *(M11)*
- [ ] **183.** It flickers before it goes out, with just enough time to reach something *(M11)*
- [ ] **184.** An empty one fills up under open sky, and not under a roof. That can be worked out by looking at it *(M11)*
- [ ] **185.** Take one to a shelter while it is empty, and sleep. It is still empty, and the place it came from stays bare *(M11)*
- [ ] **186.** Climb `DWWL_E01` or a spire with one. It saves a rope or two, but doesn't replace them *(M9, M11)*
- [ ] **187.** `exceptionLog.txt` has no errors from Downstream *(extra)*

### Session 18: Coils, scenes and repairs
Added on December 26, 2026, for what the other sessions don't cover. Any slot will do. `downstream_forebear finished east` is the quick way to an east Heir.

- [ ] **188.** In `DEWL_C03`, `C04`, `C05` and `E03`, and `DSPR_E03` and `E06`, it is clear that the ribbed part of a coil kills and the hub at its end doesn't. The jumps past them are fair, and none is easier than the rest of the way inside *(M9)*
- [ ] **189.** As the east Heir, the fallen `DEWL_C03`, `DEWL_C05` and `DSPR_E06` can be crossed both ways *(M9, M10)*
- [ ] **190.** Each slugcat's opening plays through and ends in the right room *(M12)*
- [ ] **191.** The Heir's ending goes from the white to its pictures, then to credits that open on "Rain World Downstream". Afterwards the campaign menu shows him ascended *(M7, M12)*
- [ ] **192.** Continue the Forebear after he has lit a lamp. He wakes in his last shelter, and nothing about his save is odd *(M5, M12)*
- [ ] **193.** With Downpour and The Watcher both off, finish the Heir. The credits lead back to the menu, not to an empty screen *(M7)*
- [ ] **194.** Start a Forebear, note `downstream_key`, and die before he first sleeps. The key is still the same *(M7)*
- [ ] **195.** Kill the lizards of a den where something new lives in the Heir's time, such as a rimecoat. It is still there for the Heir *(M10)*
- [ ] **196.** The Heir's in-game map shows what the gates cost him, and nothing on a broken one *(M7, M10)*
- [ ] **197.** The rimecoat can be heard, and stays out past the end of a cycle *(M11)*
- [ ] **198.** The Leviathan in `DSLU_G04` is seen before it is met, and the way across is out of its reach *(M8)*
- [ ] **199.** Still Water stands far off behind the East Wall and the tops of the spires: whole for the Forebear, leaning for the west Heir and fallen for the east one *(M10)*
- [ ] **200.** `exceptionLog.txt` has no errors from Downstream *(extra)*

## Project layout

```text
rw-mod/
  OUTLINE.md
  Downstream a Rain World successor game plan.md
  src/                      C# code
    Downstream.csproj
    Plugin.cs
    Slugcats.cs             the two campaign names
    History/                record, lock, inherit
    Eras/                   timelines and what the Heir finds
    Debug/                  Dev Console commands
    Forebear/               the rope scarf
    Looks/                  the dark tail they share, and Still Water far off
    Heir/                   speed, fur and its colour
    CampaignMenu/           the mark and the glow, and the Heir ascended
    Gate/                   key, deep gate, the ending and the Heir's gate karma
    Gear/                   ropes, sails, updrafts, resin and drift cells
    Sluice/                 the great sluice and the water it changes
    Towers/                 the lamps, and where the Heir starts
    Screens/                camera changes, the empty timer, arrival songs and the credits title
    Story/                  the painted scenes
    Futures/                the Heir's weather, failed gates and the scavengers' fate
    Creatures/              rimecoat, linewalker, sailback and Miros tunnels
  mod/                      copied into the game's mods folder
    modinfo.json            id: melons.downstream
    slugbase/               forebear.json, heir.json
      timelines/            forebear, heirwest, heireast
      scenes/
      slideshows/           the story scenes
    scenes/                 their pictures, in layers
    world/                  one folder per region, plus gates
    plugins/                the built code
```

`HANDOFF.md` describes the tools. To build and copy the mod into the game, close Rain World and run this in the project folder:

```powershell
dotnet build src/Downstream.csproj -t:Install
```

**Already installed:** SlugBase 2.9.3, RegionKit 3.20.5, Pom 3.2, Fisobs 5.1.1, Dev Console 1.9.0 and the .NET 8 SDK. SlugBase is the only one the mod needs from the start. Fisobs may help with new items and creatures, but check that it works on v1.11.8 first.

## Watch out for

- **Mods changed mid-session:** the game refuses to save if the enabled mods differ from when the save was loaded (`PlayerProgression.SaveToDisk`). It can look like a history bug.
- **Blocked routes:** flooding, fallen cables and stuck gates can combine badly. Check every combination of tower and sluice for a way down.
- **Too many states:** two towers and two sluice positions already make four versions of the lowlands, before scavengers and lizards. Keep those last two to creatures and decoration, not room shape.
- **If it has to shrink:** cut 1 is already taken. Next are folding the Sluiceworks into the Gutterlands, then dropping the second future.

## Left to playtests

- Pattern length: four, five or six symbols
- Whether long wall sprints should burn a quarter pip
- Whether the cold and stormy futures are equally hard
