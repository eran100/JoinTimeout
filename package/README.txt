JOIN TIMEOUT 1.0.0 for Nuclear Option (made for game 0.35.4, BepInEx 5)

WHAT IT DOES
The game drops a player it hasn't heard from for 30 seconds. A very large custom map can freeze
the game for longer than that while it loads. This mod raises the limit to 120 seconds.
It doesn't make the map load faster: the game will still freeze for a while. Just wait.

INSTALL (the host AND everyone joining)
1. Close the game.
2. Copy the BepInEx folder from this zip into your game folder and let it merge. You should get:
      <game folder>\BepInEx\plugins\JoinTimeout\JoinTimeout.dll
   Game folder: Steam > right-click Nuclear Option > Manage > Browse local files.
3. Start the game.

CHECK THAT IT WORKS
Host or join a game, then open <game folder>\BepInEx\LogOutput.log and look for:
   [Info   :Join Timeout] Limit raised from 30 s to 120 s.
If it says the limit was left alone or unchanged, the game has been updated and the mod does nothing.

CHANGE THE LIMIT
Edit TimeoutSeconds (30 to 600) in <game folder>\BepInEx\config\eran.jointimeout.cfg
with the game closed. Everyone should use the same value.

GOOD TO KNOW
If someone's game hangs or their connection drops, they can stay in the lobby for up to
2 minutes before they are removed. If the host is lost, you may wait that long too.

REMOVE
Close the game and move the JoinTimeout folder out of BepInEx\plugins.
