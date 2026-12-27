using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using GanExtendDisplay.Config;
using GanExtendDisplay.Formatting;
using HarmonyLib;

namespace GanExtendDisplay.Hooks;

internal static class Enchantments
{
    private static bool IsVisible => Settings.Modules[ModuleId.Enchant].IsVisible;

    /// <summary>
    /// Non-skipping Prefix: wraps vanilla Element.AddEncNote's built-in funcText callback
    /// so all vanilla rendering and other mods remain 100% intact.
    /// </summary>
    [HarmonyPrefix]
    [HarmonyPatch(typeof(Element), nameof(Element.AddEncNote))]
    private static void AddEncNote_Prefix(
        ElementContainer.NoteMode mode,
        ref Func<Element, string, string>? funcText)
    {
        if (!IsVisible)
            return;

        if (mode is not (ElementContainer.NoteMode.Default or ElementContainer.NoteMode.BonusTrait))
            return;

        var original = funcText;
        funcText = (element, text) =>
        {
            if (original is not null)
                text = original(element, text);
            return EnchantNote.AppendNumericValue(element, text);
        };
    }

    /// <summary>
    /// Surgically augments the flag check before appending " (" + element.Value + ")"
    /// in vanilla DNA.WriteNote so gene values also show for feats/abilities/slots
    /// without replacing vanilla DNA.WriteNote.
    /// </summary>
    [HarmonyTranspiler]
    [HarmonyPatch(typeof(DNA), nameof(DNA.WriteNote))]
    private static IEnumerable<CodeInstruction> DNA_WriteNote_Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        var codes = new List<CodeInstruction>(instructions);
        for (int i = 0; i + 2 < codes.Count; i++)
        {
            if ((codes[i].opcode == OpCodes.Brfalse || codes[i].opcode == OpCodes.Brfalse_S)
                && codes[i + 1].IsLdloc()
                && codes[i + 2].opcode == OpCodes.Ldstr
                && codes[i + 2].operand is " (")
            {
                var call = CodeInstruction.Call(typeof(Enchantments), nameof(ShouldShowDnaValue));
                call.MoveLabelsFrom(codes[i]);
                codes.Insert(i, call);
                break;
            }
        }
        return codes;
    }

    public static bool ShouldShowDnaValue(bool vanillaFlag) =>
        vanillaFlag || IsVisible;
}
