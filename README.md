# Join Timeout

A small [BepInEx 5](https://github.com/BepInEx/BepInEx) mod for Nuclear Option that stops players timing out while a very large custom map loads.

The game drops a player it hasn't heard from for 30 seconds. A very large map can freeze the game for longer than that, so joining fails. This mod raises the limit to 120 seconds. It doesn't make the map load any faster.

Made for game version 0.35.4. It has been used to join a host on a 261 x 261 km map, where loading took about 40 seconds.

## Install

**The host and everyone joining need it.**

1. Close the game.
2. Download the zip from Releases and copy its `BepInEx` folder into your game folder.
3. Start the game.

When you host or join, `BepInEx\LogOutput.log` should say `Limit raised from 30 s to 120 s.`

## Settings

`BepInEx\config\eran.jointimeout.cfg` appears after the first start. `TimeoutSeconds` can be 30 to 600. Everyone should use the same value.

## Good to know

- If someone's game hangs or their connection drops, they can stay in the lobby for up to 2 minutes.
- If a game update changes the limit, the mod leaves it alone and says so in the log.
- To remove it, close the game and move the `JoinTimeout` folder out of `BepInEx\plugins`.

## Build

You need Windows and the game with BepInEx 5 installed. No game files are included here.

```powershell
.\build.ps1      # builds build\JoinTimeout.dll against your installed game
.\package.ps1    # makes release\JoinTimeout-<version>.zip
```

For a new version, change the three version numbers in `src/Plugin.cs`, build, package, then attach the zip to a GitHub release tagged `v<version>`.
