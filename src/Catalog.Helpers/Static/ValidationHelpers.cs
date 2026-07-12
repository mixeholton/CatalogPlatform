using System.Text.RegularExpressions;

namespace Catalog.Helpers.Static;

public static class ValidationHelpers
{
    private static readonly Regex EmailRegex = new(
        @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    public static bool IsEmail(string? s)
        => !string.IsNullOrWhiteSpace(s) && EmailRegex.IsMatch(s);

    public static bool IsStrongPassword(string? p)
    {
        if (string.IsNullOrWhiteSpace(p) || p.Length < 8) return false;
        return p.Any(char.IsUpper)
            && p.Any(char.IsLower)
            && p.Any(char.IsDigit)
            && p.Any(c => !char.IsLetterOrDigit(c));
    }

    public static bool IsIsbn(string? s)
    {
        if (string.IsNullOrWhiteSpace(s)) return false;
        var digits = s.Where(char.IsDigit).Count();
        return digits is 10 or 13;
    }
}
