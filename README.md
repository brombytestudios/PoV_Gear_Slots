![PoV Gear Slots](https://cdn.hexium.gg/upload/3524/images/fd4e614b587eab076b73ee1c.png)

# PoV Gear Slots

> **Unofficial sub mod** by Valheim_Senfdeckel. It is not part of Path of Valheiman and is not made, supported or endorsed by treextr or by the authors of the other mods it works with.

Client add-on for **Path of Valheiman 7** together with **SeneaL UI 1.2.10**: sorts out quiver, backpack and cape slots.

## Features

- **Quivers:** the nine Hunter_Legacy quivers go into PoV's quiver cell (3 arrow cells each). Hunter_Legacy's own quiver field is hidden in SeneaL UI. Only one quiver is worn at a time.
- **Backpack:** a new PoV cell for backpacks next to the cape cell. The backpack stays the real shoulder item, so AdventureBackpacks keeps working, and SeneaL UI holds the cape beside it. The cape cell takes capes only.
- **Set bonuses:** the cape held beside a worn backpack counts for set bonuses. With SeneaL PoV Bridge 4.9.0 the Bridge does this itself and this mod leaves it to the Bridge (see Compatibility).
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
| Sets | Count held cape | true | The held cape counts for set bonuses (next game start). No effect while SeneaL PoV Bridge counts it (see Compatibility) |
| Debug | Trace | true | Log equip events of shoulder item, held cape and quivers (at most 200 lines per start) |

## Compatibility

- Requires Path of Valheiman 7 and SeneaL UI 1.2.10. Hunter_Legacy and AdventureBackpacks are optional. PoV 7 is not on Hexium yet, so this package lists only SeneaL UI: install PoV 7 yourself. PoV 6 is no longer supported; older versions listed PoV 6.0.16 as a dependency.
- **SeneaL PoV Bridge 4.9.0 (optional):** its part `CapeSlotFixes` counts the held cape for set bonuses and keeps a worn quiver from taking the held cape's place. Since 1.0.4 this mod checks at game start whether the Bridge has hooked these two places and then leaves each of them to the Bridge, so the cape is not counted twice. The log says which one is active. The switch is then the Bridge's `[Parts] CapeSlotFixes`. With that part off, with an older Bridge or without the Bridge, this mod does both itself as in 1.0.3. The quiver cell and the backpack cell of this mod are unchanged.
- **Path of Valheiman 7.0.2 (beta):** version 1.0.3 has been in use on our server; a player's log shows the quiver, backpack and cape cells working, without errors.
- **Path of Valheiman 7.2.1 and 7.3.0 (beta):** 1.0.4 is part of our players' setup since 2026-12-07, first with PoV 7.2.1 and since that evening with PoV 7.3.0. The PoV code it uses is unchanged in 7.3.0. Before that it was started under PoV 7.2.1 in a test client with SeneaL UI 1.2.10, SeneaL PoV Bridge 4.9.0, Hunter_Legacy 1.1.16 and AdventureBackpacks 2.4.11. The log shows the nine quivers registered, a worn backpack in its cell with the cape held beside it, and both places left to the Bridge, without warnings or errors from this mod. No Hunter_Legacy quiver was worn in that run.
- **Path of Valheiman 7.5.1:** 1.0.4 is part of our players' setup since 2026-12-09 (our Version 3.0.0). Before that, a free test under 7.5.1 with one player (about 17 minutes) loaded 101 plugins on the client, none failed, and the log had no error lines from this mod. Read from the IL, every PoV place it uses is still there in 7.5.0 and 7.5.1. One of them changed in 7.5.0 (`Gear.EquipmentApi.Capacity`, a new fallback for quivers of other mods); read from the IL, it does not apply to the quivers this mod registers.
- 1.0.5 is the same code as 1.0.4; only the version number changed (compared in the IL). Everything above was run with 1.0.4 or older.
- 1.0.4 has not been run on 7.0.2. Without the Bridge's `CapeSlotFixes` its code does the same as 1.0.3.
- The set bonus count is not tested in game yet, neither this mod's own (since 1.0.3) nor together with the Bridge.

## Credits

- [Path of Valheiman](https://valheim.hexium.gg/mods/treextr/PathOfValheiman) by treextr, [SeneaL UI](https://valheim.hexium.gg/mods/seneaL/SeneaL_UI) by seneaL, SeneaL PoV Bridge by SatanicPanic, Hunter_Legacy by Dreanegade and AdventureBackpacks by Vapok. This is an **unofficial add-on**, not affiliated with or endorsed by any of these authors. It ships none of their code or graphics and hooks into them at runtime.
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
