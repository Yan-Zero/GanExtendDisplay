using System;
using BepInEx.Configuration;
using GanExtendDisplay.Core;

namespace GanExtendDisplay.Config;

internal sealed record ModuleSpec(
    ModuleId Id,
    string ConfigKey,
    DisplayOption DefaultOption,
    string Description
);

internal sealed class ModuleEntry
{
    public ModuleId Id { get; }
    public ConfigEntry<DisplayOption> Mode { get; }

    public event Action<ModuleId>? Changed;

    public ModuleEntry(ConfigFile config, string section, ModuleSpec spec)
    {
        Id = spec.Id;
        Mode = config.Bind(section, spec.ConfigKey, spec.DefaultOption, spec.Description);
        Mode.SettingChanged += (_, _) => Changed?.Invoke(Id);
    }

    public bool ShouldPatch => DisplayState.ModEnabled && Mode.Value != DisplayOption.Disable;

    public bool IsVisible => Mode.Value switch
    {
        DisplayOption.Keep => true,
        DisplayOption.Hide => DisplayState.ShowHidden,
        _ => false,
    };
}
