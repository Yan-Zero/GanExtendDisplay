using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using GanExtendDisplay.Config;
using GanExtendDisplay.Formatting;
using HarmonyLib;

namespace GanExtendDisplay.Hooks;

internal static class CharaHover
{
    private static readonly FieldInfo ShowExtraField =
        AccessTools.Field(typeof(CoreDebug), nameof(CoreDebug.showExtra));

    private static bool IsVisible => Settings.Modules[ModuleId.Chara].IsVisible;

    [HarmonyPostfix]
    [HarmonyPatch(typeof(Chara), nameof(Chara.GetHoverText))]
    private static void GetHoverText_Postfix(Chara __instance, ref string __result)
    {
        if (!IsVisible)
            return;

        __result = CharaTooltip.BuildHoverText(__instance, __result);
    }

    /// <summary>
    /// Surgically augments only the condition-value check inside vanilla Chara.GetHoverText2
    /// without skipping or duplicating vanilla logic.
    /// </summary>
    [HarmonyTranspiler]
    [HarmonyPatch(typeof(Chara), nameof(Chara.GetHoverText2))]
    private static IEnumerable<CodeInstruction> GetHoverText2_Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        var codes = new List<CodeInstruction>(instructions);
        for (int i = 0; i + 3 < codes.Count; i++)
        {
            if (codes[i].LoadsField(ShowExtraField)
                && (codes[i + 1].opcode == OpCodes.Brfalse || codes[i + 1].opcode == OpCodes.Brfalse_S)
                && codes[i + 3].opcode == OpCodes.Ldstr
                && codes[i + 3].operand is "(")
            {
                codes.Insert(i + 1, CodeInstruction.Call(typeof(CharaHover), nameof(ShouldShowConditionDetails)));
                break;
            }
        }
        return codes;
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(Chara), nameof(Chara.GetHoverText2))]
    private static void GetHoverText2_Postfix(Chara __instance, ref string __result)
    {
        if (!IsVisible)
            return;

        __result = CharaTooltip.AppendHoverText2(__instance, __result);
    }

    public static bool ShouldShowConditionDetails(bool vanillaShowExtra) =>
        vanillaShowExtra || IsVisible;
}
