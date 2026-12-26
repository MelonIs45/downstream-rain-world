# Downstream

A Rain World mod: two new slugcats and new regions.

At the start of each session, read `HANDOFF.md`, then `OUTLINE.md`.

## Build

```powershell
dotnet build src/Downstream.csproj -p:SteamApps="D:\Steam\steamapps"
```

This only builds. Adding `-t:Install` also installs it, with the game closed.

## Where things are

- **Decompiled game code (v1.11.8):** `C:\Users\ryanp\Documents\CS\Claude\rw-decompiled`. Never copy it into this repository.
- **Logs:** in `D:\Steam\steamapps\common\Rain World`. `BepInEx\LogOutput.log` has the mod's own lines, `exceptionLog.txt` has errors and only exists if there were any, and `consoleLog.txt` has the game's.

## Rules

- Check the decompiled source before hooking any game method.
- Never soften the difficulty.
- No Claude session links in commits or PRs.
