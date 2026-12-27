using System;
using System.Collections.Generic;
using BepInEx.Configuration;

namespace GanExtendDisplay.Config;

internal static class Settings
{
    private const string ModuleSection = "Affected Display";
    // Keep legacy section name for backwards compatibility with existing user .cfg files
    private const string CharaSection = "Extend Charater Display";

    private static readonly ModuleSpec[] ModuleSchema =
    [
        new(ModuleId.Chara,        "Character Display",       DisplayOption.Keep, "Additional hover info for characters."),
        new(ModuleId.Thing,        "Thing Display",           DisplayOption.Keep, "Additional hover info (level, rarity, material, price) for items on the ground."),
        new(ModuleId.Interact,     "Interact Display",        DisplayOption.Keep, "Additional hover info for zones and harvest/growth tasks."),
        new(ModuleId.Notification, "Notification UI Display", DisplayOption.Keep, "Show numeric values on condition, stat, and buff notification widgets."),
        new(ModuleId.Enchant,      "Enchant Display",         DisplayOption.Keep, "Show numeric enchantment values on equipment and DNA tooltips."),
    ];

    private static readonly CharaLineSpec[] CharaLineSchema =
    [
        new(CharaLineId.Line1,      "Display Line1",           DisplayOption.Keep, 18, "Line1: Sex Age [Race Job AI] ArmorSkill AttackStyle"),
        new(CharaLineId.Line2,      "Display Line2",           DisplayOption.Keep, 18, "Line2: HP DV PV Speed"),
        new(CharaLineId.Line3,      "Display Line3",           DisplayOption.Hide, 18, "Line3: SP Hunger Works/Hobbies"),
        new(CharaLineId.Line4,      "Display Line4",           DisplayOption.Hide, 18, "Line4: MP Weight EXP"),
        new(CharaLineId.Resist,     "Display Line Resist",     DisplayOption.Hide, 14, "LineResist: Elemental resistances"),
        new(CharaLineId.Attributes, "Display Line Attributes", DisplayOption.Hide, 14, "LineAttributes: Eight core attributes"),
        new(CharaLineId.Favgift,    "Display Line Favgift",    DisplayOption.Hide, 14, "LineFavgift: Favorite gift category and food",
            "Even if disabled, known preferences still follow vanilla display"),
        new(CharaLineId.Act,        "Display Line Act",        DisplayOption.Hide, 14, "LineAct: Active abilities and parent elements"),
    ];

    private static readonly Dictionary<ModuleId, ModuleEntry> _modules = [];
    private static readonly Dictionary<CharaLineId, CharaLineEntry> _charaLines = [];

    public static IReadOnlyDictionary<ModuleId, ModuleEntry> Modules => _modules;
    public static IReadOnlyDictionary<CharaLineId, CharaLineEntry> CharaLines => _charaLines;

    public static event Action<ModuleId>? ModuleChanged;

    public static void Initialize(ConfigFile config)
    {
        _modules.Clear();
        _charaLines.Clear();

        foreach (var spec in ModuleSchema)
        {
            var entry = new ModuleEntry(config, ModuleSection, spec);
            entry.Changed += id => ModuleChanged?.Invoke(id);
            _modules[spec.Id] = entry;
        }

        foreach (var spec in CharaLineSchema)
        {
            _charaLines[spec.Id] = new CharaLineEntry(config, CharaSection, spec);
        }
    }
}
