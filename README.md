<p align="center"><img src="docs/logo.png" alt="Downstream" width="720"></p>

A campaign and region mod for [Rain World](https://store.steampowered.com/app/312520/Rain_World/). Climb out of a drowned world as one slugcat. Centuries later, come back down through it as another.

| The Forebear | The Heir |
| --- | --- |
| ![The Forebear looks up between two walls that vanish into cloud](docs/forebear.jpg) | ![The Heir stands at the end of a broken beam above the clouds](docs/heir.jpg) |
| Swept from his home by a flood, with nowhere left to go but up. Climb the west tower or the east one and light the lamp. | Born above the clouds, long after. Slow when hungry, fast when well fed, and a long way from the bottom. Finish the Forebear's story to unlock him. |

## What the first one leaves behind

The Heir's world is built from the Forebear's save:

- Spears he stuck in walls are still there, rusted into poles.
- Ropes he hung and things he stored in shelters are waiting.
- The tower he climbed decides which of two futures the Heir wakes up in.
- The lizards he killed and how he treated the scavengers matter too.

## What's in it

- Eight connected regions with more than 200 rooms, many of them fallen further by the Heir's time
- Climbing gear: ropes, sails, cling resin and drift cells
- New creatures, some of them friendly
- Painted openings and endings for both slugcats

It is still an early version. The balance and the art of each region are being worked on, and it isn't on the Steam Workshop yet.

## Installing it from here

You need:

- Rain World on Steam, started at least once with [SlugBase](https://steamcommunity.com/sharedfiles/filedetails/?id=2933196558) and [Dev Console](https://steamcommunity.com/sharedfiles/filedetails/?id=2920528044) subscribed. The mod runs without Dev Console, but building it needs both.
- The .NET SDK (8.0 was used) and the .NET Framework 4.8 Developer Pack.

Close the game, then run this in the project's folder:

```powershell
dotnet build src/Downstream.csproj -t:Install
```

If your Steam library is somewhere else, add its location, for example `-p:SteamApps="D:\SteamLibrary\steamapps"`. Then turn on SlugBase and Downstream in the game's Remix menu.

Downpour and The Watcher are optional. The Heir's cold weather and one of the creatures need either of them.

## Finding your way around

| Where | What |
| --- | --- |
| [`src`](src) | The mod's code |
| [`mod`](mod) | Everything that gets copied into the game: rooms, pictures and settings |
| [`tools`](tools) | Scripts that build the rooms, paint the story pictures and test the mod |
| [`OUTLINE.md`](OUTLINE.md) | The plan, and what is built and tested. **It gives the whole story away** |
| [`HANDOFF.md`](HANDOFF.md) | Where things stand, for whoever works on it next |

Downstream is a fan project and isn't connected to Videocult.
