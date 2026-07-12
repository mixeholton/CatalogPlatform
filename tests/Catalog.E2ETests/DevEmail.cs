using System.Text.RegularExpressions;

namespace Catalog.E2ETests;

/// <summary>
/// Reads the 6-digit 2FA codes that LogEmailSender writes to the API's console log
/// (captured by test-e2e.sh into "test-e2e-api.log"; override with CATALOG_API_LOG).
/// </summary>
internal static class DevEmail
{
    private static readonly Regex CodeRegex = new(@"verification code is: (\d{6})", RegexOptions.Compiled);

    public static async Task<string> WaitForTwoFactorCodeAsync(string toEmail, TimeSpan? timeout = null)
    {
        var logPath = Environment.GetEnvironmentVariable("CATALOG_API_LOG") ?? "test-e2e-api.log";
        var deadline = DateTime.UtcNow + (timeout ?? TimeSpan.FromSeconds(15));

        while (DateTime.UtcNow < deadline)
        {
            if (File.Exists(logPath))
            {
                var text = await ReadAllTextSharedAsync(logPath);
                var match = CodeRegex.Matches(text).LastOrDefault();
                if (match is not null) return match.Groups[1].Value;
            }
            await Task.Delay(250);
        }

        throw new TimeoutException($"No 2FA code found for {toEmail} in '{logPath}' within the timeout.");
    }

    private static async Task<string> ReadAllTextSharedAsync(string path)
    {
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        using var reader = new StreamReader(stream);
        return await reader.ReadToEndAsync();
    }
}
