using GanExtendDisplay.Config;
using GanExtendDisplay.Formatting;
using HarmonyLib;

namespace GanExtendDisplay.Hooks;

internal static class Interactions
{
    private static bool IsVisible => Settings.Modules[ModuleId.Interact].IsVisible;

    [HarmonyPrefix]
    [HarmonyPatch(typeof(WidgetMouseover), nameof(WidgetMouseover.Show))]
    private static void WidgetMouseover_Show_Prefix(ref string s)
    {
        if (!IsVisible)
            return;

        if (EMono.scene.mouseTarget?.target is Zone zone)
            s = $"{s} Lv.{zone.DangerLv}";
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(BaseTaskHarvest), nameof(BaseTaskHarvest.GetText))]
    private static void BaseTaskHarvest_GetText_Postfix(BaseTaskHarvest __instance, ref string __result)
    {
        if (!IsVisible)
            return;

        __result = HarvestTooltip.BuildTaskText(__instance, __result);
    }
}
