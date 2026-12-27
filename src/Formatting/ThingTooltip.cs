using GanExtendDisplay.Styling;
using UnityEngine;

namespace GanExtendDisplay.Formatting;

internal static class ThingTooltip
{
    public static string BuildHoverText(Thing thing, string vanillaText)
    {
        if (thing.isChara)
            return vanillaText;

        var result = thing.isNPCProperty ? $"{vanillaText}(x)" : vanillaText;
        var rarity = Palette.GetRarity(thing.rarity);
        var header = $"{rarity.Symbol.TagColor(rarity.Color)} Lv.{thing.LV} ".TagColor(rarity.Color);
        var price = $"¤ {thing.GetPrice(CurrencyType.Money, false, PriceType.Default, null)}".TagSize(14);
        var lockInfo = thing.c_lockLv > 0
            ? $" Lock.Lv.{thing.c_lockLv.ToString().TagColor(Color.yellow)}"
            : "";

        return $"{header}{thing.material.GetName()} {result} {price}{lockInfo}";
    }
}
