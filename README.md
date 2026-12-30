# Quick Mod Loader for Caves of Qud

A mod for [Caves of Qud](https://www.cavesofqud.com/) that makes the game start sooner when you play with many mods.

Qud builds every mod from its source code again each time it starts, one after another. Quick Mod Loader lets it take what it built last time, as long as that would come out the same. With 79 mods the main menu came after 38 seconds instead of two to four minutes. With a few mods there is little to win.

## Installing

1. Download this repository (Code, Download ZIP) and unpack it.
2. Copy the folder `QuickModLoader` into the `Mods` folder of your saves. On Windows that is `%USERPROFILE%\AppData\LocalLow\Freehold Games\CavesOfQud\Mods`, on Linux `~/.config/unity3d/Freehold Games/CavesOfQud/Mods`.
3. The game's option "Allow scripting mods" has to be on, as for every mod with code.

The first start builds everything as usual. From the second one on it is faster. To remove it, delete the folder. If you have it from when it was called Kept Mods, delete the folder `KeptMods` first.

## When a mod is built again

By itself, whenever one of these changed: its source files, the game, the file that was built, or another mod that it builds upon. So an update of a mod or of the game needs nothing from you.

- The compiler's warnings about a mod appear only when it is built. If you make mods and want to see them all, delete the folder `ModAssemblies` in the folder of your saves.
- `build_log.txt`, in the folder of your saves, says "Kept from an earlier start" for each mod that was not built again.
- If something goes wrong with keeping a mod, it is built as usual.

Tried on Windows with game version 2.0.213. It compiles for 2.0.211 as well, but has not been run there, nor on Linux.

## Licence

[MIT](LICENSE). Written with the help of AI.
