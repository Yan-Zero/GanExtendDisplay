using System;
using System.Collections.Generic;
using System.Text;
using GanExtendDisplay.Config;
using GanExtendDisplay.Styling;
using UnityEngine;

namespace GanExtendDisplay.Formatting;

internal static class CharaTooltip
{
    private sealed record LineRenderer(CharaLineId Id, Func<Chara, string> Render, bool PrependNewLine = true);

    private static readonly int[] CoreAttributeIds = [70, 71, 72, 73, 74, 75, 76, 77];

    private static readonly LineRenderer[] HoverLines =
    [
        new(CharaLineId.Line1,      FormatLine1),
        new(CharaLineId.Line2,      FormatLine2),
        new(CharaLineId.Line3,      FormatLine3),
        new(CharaLineId.Line4,      FormatLine4),
        new(CharaLineId.Resist,     FormatResists, PrependNewLine: false),
        new(CharaLineId.Attributes, FormatAttributes),
    ];

    public static string BuildHoverText(Chara chara, string vanillaText)
    {
        var sb = new StringBuilder(256);
        sb.Append(FormatLevelAndThreat(chara));
        sb.Append(FormatRarityPrefix(chara));
        sb.Append(FormatAffinityPrefix(chara));
        sb.Append(vanillaText);

        foreach (var line in HoverLines)
        {
            var entry = Settings.CharaLines[line.Id];
            if (!entry.ShouldShowFor(chara))
                continue;

            var content = line.Render(chara);
            if (string.IsNullOrEmpty(content))
                continue;

            if (line.PrependNewLine)
                sb.Append(Environment.NewLine);

            sb.Append(content.TagSize(entry.Size));
        }

        return sb.ToString();
    }

    public static string AppendHoverText2(Chara chara, string vanillaText)
    {
        var sb = new StringBuilder(vanillaText);

        var favEntry = Settings.CharaLines[CharaLineId.Favgift];
        if (favEntry.ShouldShowFor(chara))
        {
            var favRaw = "favgift".lang(
                chara.GetFavCat().GetName().ToLower(),
                chara.GetFavFood().GetName()
            );
            if (!vanillaText.Contains(favRaw))
            {
                sb.Append(Environment.NewLine);
                sb.Append(favRaw.TagSize(favEntry.Size));
            }
        }

        var actEntry = Settings.CharaLines[CharaLineId.Act];
        if (actEntry.ShouldShowFor(chara) && !EClass.debug.showExtra)
        {
            var acts = FormatActs(chara, actEntry.Size);
            if (acts.Length > 0)
            {
                sb.Append(Environment.NewLine);
                sb.Append(acts);
            }
        }

        return sb.ToString();
    }

    private static string FormatAffinityPrefix(Chara chara)
    {
        int affinity = chara._affinity;
        if (affinity <= 0)
            return "";

        var heart = (affinity > 74 ? "♥" : "♡")
            .TagSize(Mathf.Clamp(affinity / 10 + 10, 12, 20))
            .TagColor(new Color(0.5f, Math.Min(1f, 0.5f + affinity / 100f), 0.5f));
        return $" {heart} ";
    }

    private static string FormatRarityPrefix(Chara chara)
    {
        var style = Palette.GetRarity(chara.rarity);
        return $"{style.Symbol.TagColor(style.Color)} ";
    }

    private static string FormatLevelAndThreat(Chara chara)
    {
        int pcLv = EClass.pc.LV;
        int tier = chara.LV switch
        {
            var lv when lv >= pcLv * 5 => 0,
            var lv when lv >= pcLv * 2 => 1,
            var lv when lv <= pcLv / 4 => 4,
            var lv when lv <= pcLv / 2 => 3,
            _ => 2,
        };

        var color = EClass.Colors.gradientLVComparison.Evaluate(0.25f * tier);
        var skull = tier == 0 ? " ☠ ".TagSize(30).TagColor(color) : "";
        return $" Lv.{chara.LV}".TagColor(color) + skull;
    }

    private static string FormatLine1(Chara chara)
    {
        var armor = chara.elements.GetOrCreateElement(chara.GetArmorSkill()).Name;
        var style = $"style{chara.body.GetAttackStyle()}".lang();
        return $" {Lang._gender(chara.bio.gender)} {chara.bio.TextAge(chara)}"
             + $" [{chara.race.GetName()} {chara.job.GetName()} {chara.tactics.source.GetName()}]"
             + $" {armor} {style}";
    }

    private static string FormatLine2(Chara chara)
    {
        var hpColor = chara.hp > chara.MaxHP * 0.2f ? Palette.GoodStat : Palette.LowStat;
        var speedName = chara.elements.GetElement(79)?.Name ?? "SPD";
        return "HP:".TagColor(Color.red)
             + $"{chara.hp}/{chara.MaxHP}".TagColor(hpColor)
             + $" DV:{chara.DV} PV:{chara.PV} {speedName}:{chara.Speed}";
    }

    private static string FormatLine3(Chara chara)
    {
        var spColor = chara.stamina.value > chara.stamina.max * 0.2f ? Palette.GoodStat : Palette.LowStat;
        var sb = new StringBuilder();
        sb.Append(" SP: ".TagColor(Color.green));
        sb.Append($"{chara.stamina.value}/{chara.stamina.max}".TagColor(spColor));
        sb.Append($" {chara.hunger.name}:{chara.hunger.value}/{chara.hunger.max}");

        foreach (var work in chara.ListWorks())
            sb.Append(' ').Append(work.Name);
        foreach (var hobby in chara.ListHobbies())
            sb.Append(' ').Append(hobby.Name);

        return sb.ToString();
    }

    private static string FormatLine4(Chara chara)
    {
        var mpColor = chara.mana.value > chara.mana.max * 0.2f ? Palette.GoodStat : Palette.LowStat;
        float weight = chara.ChildrenWeight / 1000f;
        float limit = chara.WeightLimit / 1000f;
        var weightColor = weight < limit * 0.8f ? Palette.GoodWeight : Palette.HighWeight;
        var weightName = Element.Get(11).GetName();

        return " MP:".TagColor(Color.blue)
             + $"{chara.mana.value}/{chara.mana.max}".TagColor(mpColor)
             + $" {weightName}:"
             + $"{(int)weight}s/{(int)limit}s".TagColor(weightColor)
             + $" EXP:{chara.exp}/{chara.ExpToNext}";
    }

    private static string FormatResists(Chara chara)
    {
        var resists = chara.elements.ListElements(x => x.source.category == "resist" && x.Value != 0);
        if (resists.Count == 0)
            return "";

        var formatted = new List<string>(resists.Count);
        foreach (var ele in resists)
            formatted.Add($"{Palette.ColorizeResistance(ele.Name, ele.id)}:{ele.Value}");

        return Palette.WrapEntries(formatted);
    }

    private static string FormatAttributes(Chara chara)
    {
        var sb = new StringBuilder(96);
        foreach (int id in CoreAttributeIds)
        {
            if (chara.elements.GetElement(id) is { } ele)
                sb.Append($" {ele.Name}:{ele.Value}");
        }
        return sb.ToString();
    }

    private static string FormatActs(Chara chara, int fontSize)
    {
        var items = chara.ability.list.items;
        if (items.Count == 0)
            return "";

        var sb = new StringBuilder();
        for (int i = 0; i < items.Count; i++)
        {
            var act = items[i].act;
            var aliasParent = act.source.aliasParent;
            var parentSuffix = !string.IsNullOrWhiteSpace(aliasParent)
                && Element.GetName(aliasParent) is { } parentName
                    ? $"({parentName})"
                    : "";

            if (i > 0)
                sb.Append(", ");
            sb.Append(act.Name).Append(parentSuffix);
        }

        return sb.ToString().TagSize(fontSize);
    }
}
