using GanExtendDisplay.Config;
using GanExtendDisplay.Formatting;
using HarmonyLib;

namespace GanExtendDisplay.Hooks;

internal static class ThingHover
{
    [HarmonyPostfix]
    [HarmonyPatch(typeof(Thing), nameof(Thing.GetHoverText))]
    private static void GetHoverText_Postfix(Thing __instance, ref string __result)
    {
        if (!Settings.Modules[ModuleId.Thing].IsVisible)
            return;

        __result = ThingTooltip.BuildHoverText(__instance, __result);
    }
}
