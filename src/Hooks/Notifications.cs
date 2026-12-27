using GanExtendDisplay.Config;
using HarmonyLib;

namespace GanExtendDisplay.Hooks;

internal static class Notifications
{
    private static bool IsVisible => Settings.Modules[ModuleId.Notification].IsVisible;

    [HarmonyPostfix]
    [HarmonyPatch(typeof(NotificationCondition), nameof(NotificationCondition.OnRefresh))]
    private static void Condition_OnRefresh_Postfix(NotificationCondition __instance)
    {
        if (!IsVisible || EClass.debug.showExtra || __instance.condition is null)
            return;

        __instance.text = $"{__instance.text} {__instance.condition.value}";
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(NotificationStats), nameof(NotificationStats.OnRefresh))]
    private static void Stats_OnRefresh_Postfix(NotificationStats __instance)
    {
        if (!IsVisible || EClass.debug.showExtra || __instance.stats is null)
            return;

        var stats = __instance.stats();
        if (!stats.GetText().IsEmpty())
            __instance.text = $"{__instance.text}({stats.GetValue()})";
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(NotificationBuff), nameof(NotificationBuff.OnRefresh))]
    private static void Buff_OnRefresh_Postfix(NotificationBuff __instance)
    {
        if (!IsVisible || EClass.debug.showExtra || __instance.condition is null)
            return;

        __instance.text = $"{__instance.text} {__instance.condition.value}";
    }
}
