using System;
using GanExtendDisplay.Localization;
using UnityEngine;

namespace GanExtendDisplay.Config;

internal static class SettingsView
{
    private static readonly DisplayOption[] AllDisplayOptions =
    [
        DisplayOption.Keep,
        DisplayOption.Hide,
        DisplayOption.Disable,
    ];

    public static void Build(UINote note)
    {
        note.AddHeader(Strings.HotkeysHeader.Resolve());
        note.AddText(Strings.HotkeysHint.Resolve(), FontColor.Topic);
        note.Space(8);

        note.AddHeader(Strings.ModulesHeader.Resolve());
        foreach (var kv in Settings.Modules)
        {
            var (title, desc) = Strings.ModuleText(kv.Key);
            var modeEntry = kv.Value.Mode;

            note.AddDropdown(title).SetList(
                Array.IndexOf(AllDisplayOptions, modeEntry.Value),
                AllDisplayOptions,
                (opt, _) => Strings.OptionLabel(opt),
                (_, opt) => modeEntry.Value = opt,
                false
            );
            note.AddText(desc, FontColor.Topic);
            note.Space(6);
        }

        note.Space(8);
        note.AddHeader(Strings.CharaLinesHeader.Resolve());
        foreach (var kv in Settings.CharaLines)
        {
            var (title, desc) = Strings.CharaLineText(kv.Key);
            var lineEntry = kv.Value;

            note.AddDropdown(title).SetList(
                Array.IndexOf(AllDisplayOptions, lineEntry.Mode.Value),
                AllDisplayOptions,
                (opt, _) => Strings.OptionLabel(opt),
                (_, opt) => lineEntry.Mode.Value = opt,
                false
            );
            note.AddText(desc, FontColor.Topic);

            note.AddToggle(
                Strings.PcFactionOnlyLabel.Resolve(),
                lineEntry.PcFactionOnly.Value,
                isOn => lineEntry.PcFactionOnly.Value = isOn
            );

            note.AddSlider(
                Mathf.Clamp(lineEntry.FontSize.Value, 8, 36),
                val =>
                {
                    int size = Mathf.RoundToInt(val);
                    if (lineEntry.FontSize.Value != size)
                        lineEntry.FontSize.Value = size;
                    return Strings.FontSizeLabel(size);
                },
                8,
                36,
                isInt: true
            );

            note.Space(8);
        }
    }
}
