# GanExtendDisplay

An **Elin** (BepInEx / Harmony) QoL mod that displays detailed hover information for characters, ground items, harvest/zone interactions, status notifications, and equipment/DNA enchantments.

本仓库是基于原作者 **Gan@伪物** 的 [qaz13e/GanExtendDisplay](https://github.com/qaz13e/GanExtendDisplay) 进行全面架构重构后的现代化维护版本。

---

## Features / 主要功能

- **Character Hover (`Chara`)**:
  - Level & relative threat indicator (`☠`), rarity symbol, affinity heart
  - Configurable multi-line layout (`Line1..4`, Resistances, Core Attributes, Favorite Gift, Active Abilities with parent element)
  - Per-line `Keep` / `Hide` / `Disable`, `PCFactionOnly`, and font size settings
  - Condition numeric values & resistance display
- **Ground Items (`Thing`)**: Rarity badge, item level, material, price, lock level, and NPC property tag
- **Interactions (`Interact`)**: Zone danger level on mouseover; tool level check & crop growth/withering stage on harvest tasks
- **Notification Widgets (`Notification`)**: Exact numeric values on condition, stat, and buff notification widgets
- **Equipment & DNA (`Enchant`)**: Exact numeric values appended to enchantment star brackets and DNA gene entries

---

## Key Improvements Over Original / 相对原版的重构改进

- **Zero Destructive `Prefix { return false; }`**: All vanilla-replacing decompiled copies were eliminated and replaced with `Postfix`, non-skipping `Prefix` (`Element.AddEncNote` `funcText` wrapper), and surgical IL `Transpiler` hooks (`DNA.WriteNote`, `Chara.GetHoverText2`) — keeping full compatibility with new Elin updates and other mods.
- **Dynamic Harmony Patch / Unpatch**: Each module manages its own `Harmony` instance via `Core.HookManager`. Disabling a module in config or toggling the mod off (`LeftAlt + End`) immediately calls `UnpatchSelf()`, and re-enabling patches live without restarting.
- **Table-Driven Config & Native i18n UI**: Declarative schemas (`Config.Settings`) using native BepInEx enum binding (`Keep` / `Hide` / `Disable`), keeping backwards compatibility with existing `ExtendDisplay.cfg` keys, paired with Elin's native `IModConfig` settings UI localized in **English / Simplified Chinese / Japanese** (`Localization.Strings`).
- **Clean Modern Build**: SDK-style `.NET Framework 4.7.2` `.csproj` (C# preview / C# 14+ with zero-dependency compile-time polyfills) + `xmake.lua` build & one-command deploy.

---

## Controls / 快捷键

| Shortcut | Action |
|---|---|
| Hold `LeftAlt` | Temporarily reveal lines/modules set to `Hide` |
| `LeftAlt + CapsLock` | Toggle persistent display of `Hide` entries |
| `LeftAlt + End` | Toggle entire mod on/off (dynamically patches / unpatches) |
| `LeftAlt + Home` | Toggle vanilla `EClass.debug.showExtra` |

Config file is generated at `Elin/BepInEx/config/ExtendDisplay.cfg` and supports live editing via `Mod Config GUI`.

---

## Project Layout / 目录结构

```text
src/
├── Core/          # Plugin entry (IModConfig), DisplayState, dynamic HookManager, net472 Polyfills
├── Config/        # Table-driven Settings, SettingsView, ModuleEntry, CharaLineEntry, Identifiers
├── Localization/  # EN / ZH-CN / JA localized strings resolved via Lang.langCode
├── Styling/       # Rarity & resistance Palette + wrapping helpers
├── Formatting/    # CharaTooltip, ThingTooltip, HarvestTooltip, EnchantNote
└── Hooks/         # CharaHover, Notifications, ThingHover, Interactions, Enchantments
```

---

## Build & Deploy / 构建与部署

Requires **.NET SDK** (or Visual Studio MSBuild) with `.NET Framework 4.7.2` targeting pack, plus an installation of **Elin**.

### Using `xmake` (Recommended)

```powershell
# Configure (optional; Elin install path is auto-detected or read from ELIN_DIR)
xmake f -m release --elin_dir="F:\Program Files (x86)\Steam\steamapps\common\Elin"

# Build -> build/Release/GanExtendDisplay/
xmake

# Deploy directly to <Elin>/Package/GanExtendDisplay/
xmake deploy

# Clean build artifacts
xmake clean
```

### Using `dotnet` CLI

```powershell
dotnet build GanExtendDisplay.csproj -c Release -p:ElinDir="F:\Program Files (x86)\Steam\steamapps\common\Elin"
```

---

## Credits & References / 致谢与参考

- **Original Author / 原作者**: **Gan@伪物** — [qaz13e/GanExtendDisplay](https://github.com/qaz13e/GanExtendDisplay)
  - Original mod idea, display layout, and configuration key conventions originate from Gan@伪物's work, which was graciously open-sourced for community maintenance.
- **Refactored & Maintained by**: **Yan-Zero**

---

## License / 许可证

Licensed under the [Apache License, Version 2.0](LICENSE) (see also [NOTICE](NOTICE)).
