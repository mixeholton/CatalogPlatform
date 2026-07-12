using System.Globalization;

namespace Catalog.Helpers.Static;

public static class FormatHelpers
{
    public static string Money(decimal amount, string currency)
        => $"{amount.ToString("N2", CultureInfo.InvariantCulture)} {currency}";

    public static string Duration(TimeSpan t)
    {
        if (t < TimeSpan.Zero) t = TimeSpan.Zero;
        return t.TotalHours >= 1
            ? $"{(int)t.TotalHours}h {t.Minutes}m"
            : $"{t.Minutes}m";
    }

    public static string PlayerRangeText(int min, int max)
        => min == max ? $"{min} players" : $"{min}–{max} players";

    public static string RelativeTime(DateTime utc)
    {
        var diff = DateTime.UtcNow - utc;

        return diff switch
        {
            { TotalSeconds: < 60 } => "just now",
            { TotalMinutes: < 60 } => $"{(int)diff.TotalMinutes}m ago",
            { TotalHours: < 24 } => $"{(int)diff.TotalHours}h ago",
            { TotalDays: < 30 } => $"{(int)diff.TotalDays}d ago",
            _ => utc.ToString("yyyy-MM-dd")
        };
    }
}
