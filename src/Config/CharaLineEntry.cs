using BepInEx.Configuration;
using GanExtendDisplay.Core;

namespace GanExtendDisplay.Config;

internal sealed record CharaLineSpec(
    CharaLineId Id,
    string KeyPrefix,
    DisplayOption DefaultOption,
    int DefaultSize,
    string Summary,
    string? ExtraNote = null
);

internal sealed class CharaLineEntry
{
    public CharaLineId Id { get; }
    public ConfigEntry<DisplayOption> Mode { get; }
    public ConfigEntry<bool> PcFactionOnly { get; }
    public ConfigEntry<int> FontSize { get; }

    public CharaLineEntry(ConfigFile config, string section, CharaLineSpec spec)
    {
        Id = spec.Id;
        var note = string.IsNullOrEmpty(spec.ExtraNote) ? "" : $" ({spec.ExtraNote})";

        Mode = config.Bind(
            section,
            spec.KeyPrefix,
            spec.DefaultOption,
            $"{spec.Summary}.{note} Options: Keep, Hide, Disable."
        );
        PcFactionOnly = config.Bind(
            section,
            $"{spec.KeyPrefix} PCFactionOnly",
            false,
            $"{spec.Summary}: show only for player faction.{note}"
        );
        FontSize = config.Bind(
            section,
            $"{spec.KeyPrefix} Size",
            spec.DefaultSize,
            $"{spec.Summary}: font size (default: {spec.DefaultSize})."
        );
    }

    public int Size => FontSize.Value;

    public bool ShouldShowFor(Chara chara)
    {
        var visible = Mode.Value switch
        {
            DisplayOption.Keep => true,
            DisplayOption.Hide => DisplayState.ShowHidden,
            _ => false,
        };
        return visible && (!PcFactionOnly.Value || chara.IsPCFaction);
    }
}
