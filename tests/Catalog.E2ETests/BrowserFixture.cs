using Microsoft.Playwright;
using Xunit;

namespace Catalog.E2ETests;

/// <summary>
/// Shared browser instance for all tests in a class.
/// Each test gets its own context (cookies, storage isolated) and page.
/// </summary>
public sealed class BrowserFixture : IAsyncLifetime
{
    public IPlaywright? Playwright { get; private set; }
    public IBrowser? Browser { get; private set; }

    public string WebBaseUrl { get; } =
        Environment.GetEnvironmentVariable("CATALOG_WEB_URL") ?? "https://localhost:5444";
    public string ApiBaseUrl { get; } =
        Environment.GetEnvironmentVariable("CATALOG_API_URL") ?? "https://localhost:5443";

    public bool RunE2E { get; } =
        string.Equals(Environment.GetEnvironmentVariable("RunE2E"), "true", StringComparison.OrdinalIgnoreCase);

    public async Task InitializeAsync()
    {
        if (!RunE2E) return; // Tests will skip themselves; no browser needed.

        Playwright = await Microsoft.Playwright.Playwright.CreateAsync();

        // Headless by default; set HEADED=1 to watch the browser work.
        var headed = Environment.GetEnvironmentVariable("HEADED") == "1";

        Browser = await Playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = !headed,
            SlowMo = headed ? 200 : 0
        });
    }

    public async Task DisposeAsync()
    {
        if (Browser is not null) await Browser.CloseAsync();
        Playwright?.Dispose();
    }

    /// <summary>
    /// New isolated context, ignoring HTTPS errors (dev cert) and starting at
    /// the Web base URL.
    /// </summary>
    public async Task<(IBrowserContext ctx, IPage page)> NewPageAsync()
    {
        if (Browser is null) throw new InvalidOperationException("Browser not initialised.");

        var ctx = await Browser.NewContextAsync(new BrowserNewContextOptions
        {
            IgnoreHTTPSErrors = true,    // dev cert
            BaseURL = WebBaseUrl,
            ViewportSize = new ViewportSize { Width = 1280, Height = 800 }
        });

        var page = await ctx.NewPageAsync();
        return (ctx, page);
    }
}
