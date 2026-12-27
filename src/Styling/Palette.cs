using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace GanExtendDisplay.Styling;

internal static class Palette
{
    public readonly record struct RarityStyle(string Symbol, Color Color);

    public static readonly Color GoodStat   = new(0.73f, 1.00f, 0.82f);
    public static readonly Color LowStat    = new(1.00f, 0.67f, 0.67f);
    public static readonly Color GoodWeight = new(0.86f, 1.00f, 0.89f);
    public static readonly Color HighWeight = new(1.00f, 0.80f, 0.80f);

    private static readonly Dictionary<Rarity, RarityStyle> RarityStyles = new()
    {
        [Rarity.Crude]     = new("x",  new(0.44705883f, 0.21176471f, 0.21176471f)),
        [Rarity.Normal]    = new("",   new(0.40000000f, 0.40000000f, 0.40000000f)),
        [Rarity.Superior]  = new("△", new(0.00000000f, 0.67450980f, 1.00000000f)),
        [Rarity.Legendary] = new("◇", new(0.91372550f, 0.47450980f, 1.00000000f)),
        [Rarity.Mythical]  = new("☆", new(1.00000000f, 0.89411765f, 0.31372550f)),
        [Rarity.Artifact]  = new("★", new(1.00000000f, 0.15686275f, 0.15686275f)),
    };

    private static readonly Dictionary<int, Color> ResistanceColors = new()
    {
        [950] = new(1.0f, 0.5f, 0.2f), // Fire
        [951] = new(0.2f, 0.5f, 1.0f), // Cold
        [952] = new(1.0f, 1.0f, 0.2f), // Lightning
        [953] = new(0.5f, 0.2f, 0.5f), // Darkness
        [954] = new(0.5f, 0.2f, 1.0f), // Mind
        [955] = new(0.2f, 1.0f, 0.2f), // Poison
        [956] = new(1.0f, 0.2f, 0.2f), // Nether
        [957] = new(1.0f, 0.5f, 0.5f), // Sound
        [958] = new(0.2f, 1.0f, 0.6f), // Nerve
        [959] = new(0.6f, 0.3f, 0.2f), // Chaos
        [960] = new(1.0f, 1.0f, 0.5f), // Holy
        [961] = new(0.2f, 0.2f, 1.0f), // Magic
        [962] = new(0.2f, 0.2f, 1.0f), // Ether
        [963] = new(0.2f, 1.0f, 0.2f), // Acid
        [964] = new(1.0f, 0.2f, 0.2f), // Cut / Bleed
        [965] = new(0.2f, 0.2f, 1.0f), // Impact
        [970] = new(0.6f, 0.3f, 0.2f), // Corruption
        [971] = new(0.5f, 0.5f, 0.5f), // Damage
        [972] = new(0.2f, 0.2f, 0.2f), // Curse
    };

    public static RarityStyle GetRarity(Rarity rarity) =>
        RarityStyles.TryGetValue(rarity, out var style) ? style : new("", Color.black);

    public static string ColorizeResistance(string name, int elementId) =>
        ResistanceColors.TryGetValue(elementId, out var color) ? name.TagColor(color) : name;

    public static string WrapEntries(IReadOnlyList<string> items, int perLine = 5)
    {
        if (items.Count == 0)
            return "";

        var sb = new StringBuilder();
        for (int i = 0; i < items.Count; i++)
        {
            sb.Append(i % perLine == 0 ? Environment.NewLine : " ");
            sb.Append(items[i]);
        }
        return sb.ToString();
    }
}
