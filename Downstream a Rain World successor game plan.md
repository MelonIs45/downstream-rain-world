# Downstream: a Rain World successor game plan

Dec 23, 2026 · @Ryan

## The pitch

You climb out of a world as one slugcat, then come back down through it centuries later as another. Whatever the first one does on the way up is history by the time the second comes down.

The first slugcat has to reach the top of either iterator’s tower. That unlocks the second, who starts on that same tower and already knows the key to the bottom of the world. Reaching the bottom and ascending ends the game.

| Kept from Rain World | New here |
| --- | --- |
| Shelters, food pips and hibernation | The first slugcat’s world carries over into the second’s |
| Karma and karma gates | Two iterators on one map, and only one survives |
| Physics-heavy movement | Walls about twice the height of Five Pebbles’, with gear made for climbing them |
| Almost no hand-holding | A slugcat whose speed depends on how well fed he is |

One test decides whether a feature belongs: does it make a player stop in the second era and think “I did that”? The game never announces that a choice was recorded. Players work it out by recognising a place.

Nothing about Rain World’s difficulty is softened. Sudden deaths, demanding controls and long treks back all stay.

The Forebear and the Heir are settled names. The title, iterators, regions and new creatures still have working names.

## The two slugcats

Both sit at Survivor difficulty. The Forebear is the familiar baseline, and the Heir is faster but lives in a harsher world.

|  | The Forebear | The Heir |
| --- | --- | --- |
| Era | First | Centuries later |
| Journey | From the bottom to the top of either tower | From that tower down to the bottom of the world |
| Unlocked | From the start | When the Forebear reaches a tower |
| Colour | Slate blue | Dull rust, brightening to amber as he fills up |
| Pips to hibernate / max | 4 / 7 | 3 / 8 |
| Run speed | 1.0× | 1.0× empty to 1.75× full |
| Pole climbing | 1.0× | 1.0× empty to 1.8× full |
| Tunnel crawling | 1.0× | 1.0× empty to 1.6× full |
| Throwing, lungs, weight | Same as Survivor | Same as Survivor |
| What makes it hard | A crowded food chain and long climbs at ordinary speed | Harsher weather, long drops, and slowing down when hungry |

The 1.0× figures are Survivor’s and the top figures are Rivulet’s, from the [Rain World Wiki’s slugcat stats](https://rainworld.miraheze.org/wiki/Slugcat).

### How the Heir’s speed works

Each pip adds about 0.09× run speed, in a straight line from empty to full. Hibernating costs 3 pips, so he always wakes up slower than he went to sleep.

| Moment | Pips | Run speed | Pole climbing |
| --- | --- | --- | --- |
| Empty | 0 | 1.00× | 1.00× |
| Just enough to sleep | 3 | 1.28× | 1.30× |
| Waking after sleeping full | 5 | 1.47× | 1.50× |
| Full | 8 | 1.75× | 1.80× |

Food is scarce at the top of the tower and richer lower down. He therefore gets faster as he descends, just as the predators get worse.

His fur colour shows his speed, so players can read it without looking at the meter.

**Watch in playtests:** once he is full, nothing costs him food until he sleeps. If that feels flat, let long wall sprints burn a quarter pip.

## How the climb changes the descent

The Heir comes down the route the Forebear went up, so the player meets their own leftovers in reverse order. Changes come in three sizes.

| Size | What the Forebear does | What the Heir finds |
| --- | --- | --- |
| Small | Leaves spears stuck in a wall | They have rusted in place as permanent climbing poles |
| Small | Strings a rope up a shaft | A vine-covered line that he can use, and so can lizards |
| Small | Leaves items in a shelter | Pearls and tools are still there under the dust, but food is gone |
| Medium | Wipes out a lizard den | Its prey have overrun the area and drawn in something bigger |
| Medium | Feeds and tames a lizard | Its descendants hesitate before attacking |
| Medium | Trades with scavengers | A settled town with a merchant and a toll |
| Medium | Kills scavengers often | Wall paintings of a blue slugcat, and scavengers who attack on sight |
| Medium | Opens or shuts the great sluice | The low regions are flooded or dry |
| Large | Chooses which tower to climb | One of two futures, covered in the next section |

Four rules keep this buildable and fair:

- **Cap the small things.** Keep the last 30 spears and ropes on each wall, and one stash per shelter.
- **Never block the way down.** A change can swap one route for another, but it can’t remove the only one.
- **Good deeds aren’t always rewarded.** Feeding a lizard helps the Heir with lizards, and hurts whatever they eat.
- **Lock history at the tower.** Once the Forebear reaches the top, his world is saved. A new Forebear run makes a new history in its own slot.

## The two iterators

Both iterators are running in the Forebear’s era, and they talk through towers that rise above the clouds. By the Heir’s era, one is alive and the other has collapsed.

- **Weight of Still Water**, in the west, is failing and hiding it. Every message she sends says all is well.
- **A Lantern Left Burning**, in the east, believes her. Centuries later it is still sending messages to a tower that can’t answer.

Still Water always falls. The tower the Forebear climbs decides how.

|  | He reaches Still Water’s tower | He reaches Lantern’s tower |
| --- | --- | --- |
| At the top | His arrival trips an honest status signal, and Lantern learns the truth | Lantern shows him her latest message: all is well |
| Still Water’s fall | Slow. She stays upright as a hollow, leaning wreck | Sudden. Her upper wall lies smashed across the Middens |
| Lantern, centuries later | Weak, because it gave her most of its water | At full strength, still calling her |
| The Heir’s weather | Creeping cold, with lighter rain | Deep cold in the west, with short dry spells and violent rain in the east |
| The Heir starts | On the dead, leaning tower, alone | On the living tower, where Lantern can speak to him |

The split climate follows Rain World’s own logic: its wiki describes the shoreline turning [cold and still after Five Pebbles’ collapse](https://rainworld.miraheze.org/wiki/Shoreline).

### The key

The key is a pattern the player learns, not an item. At the top of the tower, the Forebear watches the signal lights flash five karma symbols in order. The Heir has to enter the same five at the deepest gate.

- **It is different in every history.** Five steps from six symbols gives 7,776 possible patterns, so nobody can look it up or guess it.
- **It can be found again.** The Forebear’s descendants painted it on the spire walls. The Heir can climb back up at any time to check it.
- **Weathered copies help lower down.** Three paintings on the way down each show two or three of the symbols.
- **Mistakes cost time.** Three wrong tries flood the gate chamber until the next cycle.

The game never says “remember this”. The lights repeat until the player leaves, and the gate shows the same six symbols.

The Forebear can find the deep gate early on, with its six symbols and no clue to the order. That plants the question the Heir answers.

## The map

The map is ten regions stacked from the deep gate to above the clouds. The two iterators stand at either end.

*Diagram: The Forebear climbs to either spire; the Heir descends to the Rootdeep (world cross-section · 10 regions, counting both spires as one)*

+ cloud line, no rain above
  + West Spire · dead in the Heir's era
  + East Spire · still sending in both eras
+ Still Water · a wreck in the Heir's era
+ West Wall · 4 climb bands
+ Cable Canopy · links the two walls
+ East Wall · 4 climb bands
+ Lantern · running in both eras
+ The Middens · scavenger country
+ Gutterlands · the Forebear starts here
+ Sluiceworks · holds the great sluice
+ The Rootdeep · ascension, behind the gate that only the key opens
+ Still Water → West Spire (Forebear, going up)
+ West Spire → Still Water (Heir, going down)
+ West Wall → West Spire (Forebear, going up)
+ West Spire → West Wall (Heir, going down)
+ East Wall → East Spire (Forebear, going up)
+ East Spire → East Wall (Heir, going down)
+ Lantern → East Spire (Forebear, going up)
+ East Spire → Lantern (Heir, going down)
+ The Middens → West Wall (Forebear, going up)
+ West Wall → The Middens (Heir, going down)
+ Sluiceworks → East Wall (Forebear, going up)
+ East Wall → Sluiceworks (Heir, going down)
+ Gutterlands → Cable Canopy (Forebear, going up)
+ Cable Canopy → Gutterlands (Heir, going down)
+ The Middens → The Rootdeep (Heir, going down)
+ Gutterlands → The Rootdeep (Heir, going down)
+ Sluiceworks → The Rootdeep (Heir, going down)
+ West Spire ┄ East Spire: messages between towers
+ Still Water — West Wall (side links, either way)
+ East Wall — Lantern (side links, either way)
+ West Wall — Cable Canopy (side links, either way)
+ Cable Canopy — East Wall (side links, either way)
+ The Middens — Gutterlands (side links, either way)
+ The Middens — Cable Canopy (side links, either way)
+ Gutterlands — Sluiceworks (side links, either way)

The Forebear can cross between sides through the Cable Canopy, so his choice of tower stays open until late.

| Region | In the Forebear’s era | In the Heir’s era |
| --- | --- | --- |
| The Twin Spires | Working signal towers, bright and empty | Home of his descendants, with the key painted on the walls |
| Still Water (inside) | Running hot, with rot in the lower levels | A frozen wreck, upright or shattered |
| Lantern (inside) | Orderly and well lit | Dim, or blazing, depending on the tower climbed |
| West Wall | Dry and warm to the touch | Iced over, with sections missing |
| East Wall | Wet, with steady updrafts | Overgrown and battered by rain |
| Cable Canopy | Taut cables and vulture nests | Sagging cables, some down for good |
| The Middens | Scavenger camps in the rubbish heaps | A town, a ruin, or half buried by the fallen wall |
| Gutterlands | Green drainage terraces with easy food | Marsh or frozen channels, set by the sluice |
| Sluiceworks | Working locks and deep pools | Flooded or drained, set by the sluice |
| The Rootdeep | Shut | Open to the Heir, and the end of the game |

Karma gates sit between regions as usual. In the Heir’s era some have failed: a few are stuck open, letting predators through.

## The great walls

Each wall is about twice the height of Five Pebbles’, split into four bands so the height never becomes one long repeat. The wiki gives no exact height for the original, so count its screens in the game and double that.

| Band, top to bottom | The Forebear going up | The Heir going down |
| --- | --- | --- |
| Crown, above the clouds | Safe from rain, but almost no food | His slowest stretch, on an empty stomach |
| Cloudline | Strong wind and poor visibility | Blind drops, so old ropes and spears matter most |
| Face | Sheer and open, hunted by vultures | Long glides between ledges |
| Skirt | Lizards, pipes and runoff | Fast and crowded, close to full speed |

Staying dry above the clouds comes from Rain World, where the [top of the Wall is unaffected by rain](https://rainworld.miraheze.org/wiki/The_Leg).

- **Shelters:** at least one per band, and two in the Face.
- **Pace to aim for:** about four cycles up for the Forebear, and two down for the Heir.
- **Falling:** long drops hurt or kill, just as in Rain World. Cables and ledges are there to grab, but nothing is placed to save you.

### Climbing gear

All of it is found in the world and carried by hand, so taking gear means giving up a weapon or food.

| Item | What it does | Limit | What the Heir finds later |
| --- | --- | --- | --- |
| Spear | Sticks in a wall as a pole | One pole each | A permanent pole |
| Tether spool | Fixes a rope up to one screen long | Single use | A vine-covered rope |
| Cling resin | Grips a bare wall for about 5 seconds | 3 uses | A hardened handhold where it was used |
| Sail seed | Glides, and rides updrafts upward | Tears after 3 hard landings | A sail tree where one was dropped, with fresh seeds |
| Drift cell | Makes you nearly weightless for about 8 seconds | Recharges only in Crown sunlight | Nothing, they burn out |
| Grapple worm | A living rope to swing from | Lets go if it’s scared | Fewer of them, in warm spots only |

The Forebear leans on spears, rope and resin. The Heir leans on sail seeds and whatever the Forebear left behind.

## Creatures

Most of Rain World’s creatures return. The Forebear meets them roughly as Survivor would, and the Heir meets what cold and time have left. The placements below are this plan’s proposal, not Rain World canon.

| Creature | Forebear’s era | Heir’s era |
| --- | --- | --- |
| Green and pink lizards | Common in the Gutterlands and Middens | Fewer, and sluggish in the cold |
| Blue lizards | Both walls and the Canopy | East Wall and the Canopy |
| White lizards | A few on each wall | Rule the icy West Wall, where they blend in |
| Yellow lizards | Packs in the Canopy | Smaller packs in the Middens |
| Cyan lizards | Upper East Wall | Upper East Wall, bolder |
| Strawberry lizards | Absent | Common in the cold west |
| Red lizards | One or two, late in the climb | Guarding the way to the Rootdeep |
| Vultures and king vultures | The Face of both walls | Mostly gone |
| Miros vultures | Absent | Hunt the walls in place of vultures |
| Miros birds | Tunnels under the Middens | Moved into Still Water’s wreck |
| Scavengers | Camps in the Middens | A town, or armed survivors, depending on the Forebear |
| Long legs (the rot) | A few deep inside Still Water, the first sign she is failing | Spread through her wreck |
| Centipedes and centiwings | Low regions and the Canopy | Low regions only, with red centipedes in the Rootdeep |
| Salamanders, leeches, jetfish | Sluiceworks pools | There if the sluice left water |
| Leviathan | One, in the deepest pool | Same pool if flooded, a skeleton if drained |
| Batflies, squidcadas, lantern mice | Plentiful food and helpers | Thin at the top, richer near the bottom |
| Overseers | Sent by both iterators | Lantern’s only |

**Left out:** rain deer, because the map has no open plains for them.

### Three new creatures

- **Sailback:** a broad, harmless glider that circles the updrafts. A brave player can ride one between ledges.
- **Linewalker:** a long-legged climber that eats ropes and cables. It ignores slugcats until you hang from its dinner.
- **Rimecoat:** an ambush hunter that lies under snow with only its breath showing. It lives only in the Heir’s era.

## Story, start to finish

**The Forebear climbs.**

1. A flood drives his family out of their burrow in the Gutterlands, and he is swept away from them.
2. He sees lights flashing between two towers above the clouds.
3. He learns the lowlands: food, shelters, scavengers, and a deep gate that won’t open.
4. He crosses the Canopy and sees both walls. The player picks one.
5. Inside or outside the iterator, he finds signs that Still Water is failing.
6. He reaches a spire, sees the key, and looks down at everything he climbed. His story ends as his family follow his ropes up to join him, and they become the colony the Heir is born into.

**The Heir descends.**

1. The view holds, and the weather changes. The camera finds a different slugcat in the same spot, beside a faded painting of a blue one.
2. The colony on the spire is running out of food, so he sets off downward, knowing the pattern.
3. He passes the Forebear’s ropes, spears and stashes, last placed first.
4. He crosses the ruins of the Forebear’s choices, on the wall and in the lowlands.
5. He opens the gate the Forebear couldn’t, enters the Rootdeep and ascends.

### One optional errand

Still Water’s last honest message survives on a pearl in her wreck. The Heir can carry it to Lantern before going down.

If he does, Lantern finally stops calling, and the rain above him falls silent as he enters the Rootdeep. If he doesn’t, the signal is still flashing when he leaves. Both lead to the same ascension.

## Making it

### Why a mod

The recommended route is a Rain World mod. It is the easier build, and it lets the slugcats, iterators and returning creatures stay as they are. The movement, creature behaviour, shelters and karma gates already exist in the game.

| Job | Tool |
| --- | --- |
| The two slugcats | [SlugBase](https://slimecubed.github.io/slugbase/articles/gettingstarted.html), where a settings file covers basics such as colour and starting room |
| Rooms and regions | The official [Level Editor](https://rainworldmodding.miraheze.org/wiki/Level_Editor) |
| The view above the clouds | An existing [room setting](https://rainworldmodding.miraheze.org/wiki/The_Architecture_of_Rain_World) used on the original Wall |
| Food-based speed, saved history, the gate pattern, new gear and new creatures | Your own C# code, [hooked into the game](https://rainworldmodding.miraheze.org/wiki/Getting_Started) |

A mod can also grow. Rain World’s first expansion, Downpour, [was adapted from a popular one](https://kotaku.com/indie-rain-world-years-legal-adult-swim-akupara-2000732904). Players would need Downpour for the strawberry lizards and miros vultures.

**If it becomes a separate game later:** using the same characters would need permission from Rain World’s rights holders. Without it, keep the climb, the descent and the history system, and redesign the characters and creatures as originals. This isn’t legal advice.

### Build order

Each step has a test to pass before starting the next.

1. **Two slugcats in the original map.** Set up both with their colours and pips. Pass: each one hibernates and saves correctly.
2. **The Heir’s food speed.** Code the speed and fur changes. Pass: testers can tell how full he is without looking at the meter.
3. **One room in two eras.** Stick a spear in a wall as the Forebear, then load the room as the Heir. This is the biggest technical risk, because one campaign has to read what another one saved. Pass: testers notice the spear without being told.
4. **Three screens of wall.** Add the tether spool and sail seed. Pass: climbing up and gliding down are both fun with no goal.
5. **A small complete slice.** The Gutterlands and the Skirt of one wall, in both eras, with three creatures, one gate, two shelters and five recorded changes. Pass: testers finish the climb and want to come back down.
6. **The whole map in rough rooms.** Then the gate pattern, new creatures, art and story.

### Keeping the size under control

Ten regions in two eras is close to twenty regions of work, and the two tower futures add more. Reuse each room’s layout, and change its water, ice, creatures and roughly a third of its connections.

If it has to shrink, cut in this order:

1. The insides of both iterators, leaving only the climb outside and the chamber at the top.
2. The Sluiceworks as its own region, folded into the Gutterlands.
3. The second tower future. Keep both towers climbable, but have Still Water fall the same way each time.

## Still to settle in playtests

- **How long should the pattern be?** Five symbols is a starting point. Testing may push it to four or six.
- **Does a full food meter get dull?** If so, long wall sprints could burn a quarter pip.
- **Are the two futures equally hard?** The cold one and the stormy one should both land at Survivor difficulty.
