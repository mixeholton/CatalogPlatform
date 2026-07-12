using System.Globalization;
using System.Text;

namespace Catalog.Helpers.Static;

/// <summary>
/// Pure, allocation-light string utilities. No DI, no I/O, no statefulness.
/// </summary>
public static class StringHelpers
{
    public static string Slugify(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return string.Empty;

        var normalized = input.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(normalized.Length);

        foreach (var c in normalized)
        {
            var category = CharUnicodeInfo.GetUnicodeCategory(c);
            if (category == UnicodeCategory.NonSpacingMark) continue;

            if (char.IsLetterOrDigit(c)) sb.Append(c);
            else if (c is ' ' or '-' or '_' or '.') sb.Append('-');
        }

        // Collapse repeated dashes.
        var s = sb.ToString();
        while (s.Contains("--")) s = s.Replace("--", "-");
        return s.Trim('-');
    }

    public static string Truncate(string? s, int max, string ellipsis = "…")
    {
        if (string.IsNullOrEmpty(s) || s.Length <= max) return s ?? string.Empty;
        if (max <= ellipsis.Length) return ellipsis[..max];
        return s[..(max - ellipsis.Length)] + ellipsis;
    }

    public static string? NullIfEmpty(string? s) => string.IsNullOrWhiteSpace(s) ? null : s;

    public static string Capitalize(string? s)
    {
        if (string.IsNullOrEmpty(s)) return string.Empty;
        return char.ToUpper(s[0]) + s[1..];
    }
}
