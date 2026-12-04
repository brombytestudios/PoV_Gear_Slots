# PoV Gear Slots

BepInEx plugin that sorts out backpack, cape and quiver slots under Path of Valheiman 6.0.16 together with SeneaL UI 1.2.10.

## Features

- **Quivers**: the nine Hunter_Legacy quivers are registered with PoV's quiver cell (3 arrow cells each). Hunter's own quiver field is hidden in SeneaL UI. Only one quiver is worn at a time.
- **Backpack**: a new PoV cell for backpacks next to the cape cell. The backpack stays the real shoulder item, so AdventureBackpacks keeps working, and SeneaL UI holds the cape beside it. The cape cell takes capes only.
- **Set bonuses**: the cape held beside a worn backpack counts for set bonuses.
- Every part can be switched off in the config. If a part is off, the game behaves as without this mod.
- Optional trace lines in the log for equip and unequip events that touch the shoulder item, the held cape or a quiver.

## Requirements

- Valheim with BepInEx.
- Path of Valheiman 6.0.16 (hard dependency) and SeneaL UI 1.2.10.
- Hunter_Legacy and AdventureBackpacks are optional (soft dependencies).

Unofficial add-on for Path of Valheiman by treextr, not affiliated with or endorsed by treextr. It ships no Path of Valheiman code or graphics and hooks into PoV at runtime. SeneaL UI, Hunter_Legacy and AdventureBackpacks are separate mods; this plugin ships none of their code or graphics and hooks into them at runtime.

## Installation

Put the DLL into `BepInEx/plugins/PoV_Gear_Slots/`.

Client only.

Before removing the plugin, set `Backpack / Enabled` to false and log in once, so the backpack cell is emptied.

## Configuration

`BepInEx/config/senfdeckel.povgearslots.cfg`:

| Section | Setting | Default | Meaning |
|---|---|---|---|
| Quiver | Enabled | true | Hunter_Legacy quivers go into PoV's quiver cell (applies at next game start) |
| Backpack | Enabled | true | Backpacks get their own cell; the cape cell takes capes only |
| Debug | Trace | true | Log equip and unequip events (at most 200 lines per start) |
| Sets | Count held cape | true | The held cape counts for set bonuses (applies at next game start) |

## Building

C# 5, compiled with `csc` from .NET Framework 4 via `Build-PoVGearSlots.ps1`. The script expects a local Valheim dedicated server with BepInEx and PoV next to the Tools folder; adjust the paths to build elsewhere. A test project is in `test/`.

## License

All rights reserved. The source is published for reading and reference; no permission is granted to copy, modify or redistribute it.
