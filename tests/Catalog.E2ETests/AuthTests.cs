using FluentAssertions;
using Microsoft.Playwright;

namespace Catalog.E2ETests;

public class AuthTests : E2ETestBase
{
    public AuthTests(BrowserFixture fixture) : base(fixture) { }

    [E2EFact]
    public async Task Login_valid_admin_completes_full_2FA_flow()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        await AuthHelper.SignInAsAdminAsync(page);

        page.Url.Should().NotContain("/login");
    }

    [E2EFact]
    public async Task Login_wrong_password_shows_error_banner()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        await page.GotoAsync("/login");
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await page.GetByPlaceholder("admin@catalog.local").FillAsync("admin@catalog.local");
        await page.GetByPlaceholder("Admin#12345").FillAsync("totally-wrong");
        await page.GetByRole(AriaRole.Button, new() { Name = "Sign in" }).ClickAsync();

        await Assertions.Expect(page.Locator(".error")).ToBeVisibleAsync(new() { Timeout = 5000 });
    }

    [E2EFact]
    public async Task Login_wrong_2FA_code_shows_error_banner()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        await page.GotoAsync("/login");
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await page.GetByPlaceholder("admin@catalog.local").FillAsync("admin@catalog.local");
        await page.GetByPlaceholder("Admin#12345").FillAsync("Admin#12345");
        await page.GetByRole(AriaRole.Button, new() { Name = "Sign in" }).ClickAsync();
        await Assertions.Expect(page.GetByPlaceholder("000000")).ToBeVisibleAsync(new() { Timeout = 5000 });
        await page.GetByPlaceholder("000000").FillAsync("000000");
        await page.GetByRole(AriaRole.Button, new() { Name = "Verify and sign in" }).ClickAsync();

        await Assertions.Expect(page.Locator(".error")).ToBeVisibleAsync(new() { Timeout = 5000 });
    }

    [E2EFact]
    public async Task Unauthenticated_navigation_to_protected_page_redirects_to_login()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        await page.GotoAsync("/scrum");
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        page.Url.Should().Contain("/login");
    }

    [E2EFact]
    public async Task Session_persists_across_full_page_reload()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        await AuthHelper.SignInAsAdminAsync(page);

        await page.ReloadAsync();
        await page.WaitForURLAsync(url => !url.Contains("/login"), new() { Timeout = 5000 });

        page.Url.Should().NotContain("/login");
        await Assertions.Expect(page.GetByText("Signed in as")).ToBeVisibleAsync(new() { Timeout = 5000 });
    }

    [E2EFact]
    public async Task Session_persists_in_new_tab_within_same_context()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        await AuthHelper.SignInAsAdminAsync(page);

        var page2 = await ctx.NewPageAsync();
        await page2.GotoAsync("/scrum");
        await page2.WaitForLoadStateAsync(LoadState.NetworkIdle);

        page2.Url.Should().NotContain("/login");
    }

    [E2EFact]
    public async Task Logout_clears_session_and_subsequent_navigation_redirects_to_login()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        await AuthHelper.SignInAsAdminAsync(page);
        await AuthHelper.SignOutAsync(page);

        await page.GotoAsync("/");
        await page.WaitForURLAsync(url => url.Contains("/login"), new() { Timeout = 5000 });
        page.Url.Should().Contain("/login");
    }

    [E2EFact]
    public async Task Sidebar_shows_signed_in_as_after_login()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        await AuthHelper.SignInAsAdminAsync(page);

        await Assertions.Expect(page.GetByText("Signed in as")).ToBeVisibleAsync(new() { Timeout = 5000 });
    }
}
