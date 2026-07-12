using FluentAssertions;
using Microsoft.Playwright;

namespace Catalog.E2ETests;

// Session persistence tests — kept for backward compatibility.
// New auth scenarios live in AuthTests.cs which uses AuthHelper.
public class PersistentSessionTests : E2ETestBase
{
    public PersistentSessionTests(BrowserFixture fixture) : base(fixture) { }

    [E2EFact]
    public async Task Login_persists_across_full_page_reload_and_new_tab()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        await AuthHelper.SignInAsAdminAsync(page);

        // Reloading establishes a brand-new Blazor circuit. The session should survive.
        await page.ReloadAsync();
        await page.WaitForURLAsync(url => !url.Contains("/login"), new() { Timeout = 5000 });
        page.Url.Should().NotContain("/login");
        await Assertions.Expect(page.GetByText("Signed in as")).ToBeVisibleAsync(new() { Timeout = 5000 });

        // A brand-new tab in the same browser context (shares cookies) should also be signed in.
        var page2 = await ctx.NewPageAsync();
        await page2.GotoAsync("/scrum");
        await page2.WaitForLoadStateAsync(LoadState.NetworkIdle);
        page2.Url.Should().NotContain("/login");
    }

    [E2EFact]
    public async Task Logout_clears_session_so_reload_redirects_to_login()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        await AuthHelper.SignInAsAdminAsync(page);

        await AuthHelper.SignOutAsync(page);

        await page.GotoAsync("/");
        await page.WaitForURLAsync(url => url.Contains("/login"), new() { Timeout = 5000 });
    }
}
