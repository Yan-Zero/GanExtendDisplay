using System;

namespace GanExtendDisplay.Core;

internal static class DisplayState
{
    private static bool _modEnabled = true;

    public static bool ModEnabled
    {
        get => _modEnabled;
        set
        {
            if (_modEnabled == value)
                return;
            _modEnabled = value;
            ModEnabledChanged?.Invoke(value);
        }
    }

    public static bool IsAltHeld { get; set; }
    public static bool KeepHiddenVisible { get; set; }

    public static bool ShowHidden => KeepHiddenVisible || IsAltHeld;

    public static event Action<bool>? ModEnabledChanged;
}
