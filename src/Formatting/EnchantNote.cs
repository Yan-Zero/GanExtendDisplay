using System;
using UnityEngine;

namespace GanExtendDisplay.Formatting;

internal static class EnchantNote
{
    /// <summary>
    /// Appends exact numeric value right after vanilla star brackets (e.g. "[***]" -> "[***](15)")
    /// while preserving any trailing tags such as party/faction-wide labels.
    /// </summary>
    public static string AppendNumericValue(Element element, string text)
    {
        if (string.IsNullOrEmpty(text))
            return text;

        int starStart = text.IndexOf(" [*", StringComparison.Ordinal);
        if (starStart < 0)
            return text;

        int bracketEnd = text.IndexOf(']', starStart + 2);
        if (bracketEnd < 0)
            return text;

        int value = Mathf.Abs(element.Value);
        return text.Insert(bracketEnd + 1, $"({value})");
    }
}
