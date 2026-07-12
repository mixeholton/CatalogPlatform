using Xunit;
using Xunit.Sdk;

namespace Catalog.E2ETests;

/// <summary>
/// Inherit from this for tests that need a Playwright browser.
/// Use [E2EFact] (not [Fact]) — it auto-skips when RunE2E env var isn't set.
/// </summary>
public abstract class E2ETestBase : IClassFixture<BrowserFixture>
{
    protected BrowserFixture Fixture { get; }

    protected E2ETestBase(BrowserFixture fixture)
    {
        Fixture = fixture;
    }
}

/// <summary>
/// Acts like [Fact] but is silently skipped when env var <c>RunE2E</c> is not
/// "true". This lets `dotnet test` run on the whole solution without spinning
/// up a browser, while `./scripts/test-e2e.sh` (which sets RunE2E=true) does.
/// </summary>
public sealed class E2EFactAttribute : FactAttribute
{
    public E2EFactAttribute()
    {
        if (!string.Equals(Environment.GetEnvironmentVariable("RunE2E"), "true", StringComparison.OrdinalIgnoreCase))
        {
            Skip = "E2E tests are off. Run via ./scripts/test-e2e.sh (or set RunE2E=true).";
        }
    }
}
