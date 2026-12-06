![PoV Gear Slots](https://cdn.hexium.gg/upload/3524/images/fd4e614b587eab076b73ee1c.png)

# PoV Gear Slots

> **Unofficial sub mod** by Valheim_Senfdeckel. It is not part of Path of Valheiman and is not made, supported or endorsed by treextr or by the authors of the other mods it works with.

Client add-on for **Path of Valheiman 6.0.16** together with **SeneaL UI 1.2.10**: sorts out quiver, backpack and cape slots.

## Features

- **Quivers:** the nine Hunter_Legacy quivers go into PoV's quiver cell (3 arrow cells each). Hunter_Legacy's own quiver field is hidden in SeneaL UI. Only one quiver is worn at a time.
- **Backpack:** a new PoV cell for backpacks next to the cape cell. The backpack stays the real shoulder item, so AdventureBackpacks keeps working, and SeneaL UI holds the cape beside it. The cape cell takes capes only.
- **Set bonuses:** the cape held beside a worn backpack counts for set bonuses.
- Every part can be switched off. A part that is off behaves as without this mod.

## Installation

Install with a mod manager (for example Gale), or put the DLL into `BepInEx/plugins/Valheim_Senfdeckel-PoV_Gear_Slots/`.

**Client only.** Not needed on the server.

Before removing the mod, set `[Backpack] Enabled = false` and log in once, so the backpack cell is emptied.

## Configuration

`BepInEx/config/senfdeckel.povgearslots.cfg`:

| Section | Setting | Default | Meaning |
|---|---|---|---|
| Quiver | Enabled | true | Hunter_Legacy quivers go into PoV's quiver cell (next game start) |
| Backpack | Enabled | true | Backpacks get their own cell; the cape cell takes capes only |
| Sets | Count held cape | true | The held cape counts for set bonuses (next game start) |
| Debug | Trace | true | Log equip events of shoulder item, held cape and quivers (at most 200 lines per start) |

## Compatibility

- Requires Path of Valheiman 6.0.16 and SeneaL UI 1.2.10. Hunter_Legacy and AdventureBackpacks are optional.
- **Path of Valheiman 7.0.2 (beta):** in use on our server; a player's log shows the quiver, backpack and cape cells working, without errors. PoV 7 is not on Hexium yet, so the dependency still points to 6.0.16.
- The set bonus part (1.0.3) is not tested in game yet.

## Credits

- [Path of Valheiman](https://valheim.hexium.gg/mods/treextr/PathOfValheiman) by treextr, [SeneaL UI](https://valheim.hexium.gg/mods/seneaL/SeneaL_UI) by seneaL, Hunter_Legacy by Dreanegade and AdventureBackpacks by Vapok. This is an **unofficial add-on**, not affiliated with or endorsed by any of these authors. It ships none of their code or graphics and hooks into them at runtime.
- Icon rendered with the author's own tools.

## Download

Releases are on Hexium: https://valheim.hexium.gg/mods/Valheim_Senfdeckel/PoV_Gear_Slots

## Building

C# 5, compiled with `csc` from .NET Framework 4 by the `Build-*.ps1` script in this repository. The script expects a
local Valheim dedicated server with BepInEx (and Path of Valheiman where needed) in a `server` folder next to the
`Tools` folder this project came from; adjust the paths to build elsewhere. Offline tests, where present, are in `test/`.

## License

All rights reserved. The source is published for reading and reference; no permission is granted to copy, modify or
redistribute it. See `LICENSE`.
