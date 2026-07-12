using FluentAssertions;
using Microsoft.Playwright;

namespace Catalog.E2ETests;

public class LoginFlowTests : E2ETestBase
{
    public LoginFlowTests(BrowserFixture fixture) : base(fixture) { }

    [E2EFact]
    public async Task Login_with_seeded_admin_advances_to_2FA_prompt()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        await page.GotoAsync("/login");
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // Fill credentials in the EditForm.
        await page.GetByPlaceholder("admin@catalog.local").FillAsync("admin@catalog.local");
        await page.GetByPlaceholder("Admin#12345").FillAsync("Admin#12345");

        // Click "Sign in"
        await page.GetByRole(AriaRole.Button, new() { Name = "Sign in" }).ClickAsync();

        // Should see the 2FA prompt
        await Assertions.Expect(page.GetByText("Check your email")).ToBeVisibleAsync(new() { Timeout = 5000 });

        // And a 6-digit code input
        await Assertions.Expect(page.GetByPlaceholder("000000")).ToBeVisibleAsync();
    }

    [E2EFact]
    public async Task Login_with_wrong_password_shows_error()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        await page.GotoAsync("/login");
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        await page.GetByPlaceholder("admin@catalog.local").FillAsync("admin@catalog.local");
        await page.GetByPlaceholder("Admin#12345").FillAsync("totally-wrong");

        await page.GetByRole(AriaRole.Button, new() { Name = "Sign in" }).ClickAsync();

        // An error banner appears (class="error")
        await Assertions.Expect(page.Locator(".error")).ToBeVisibleAsync(new() { Timeout = 5000 });
    }

    [E2EFact]
    public async Task Wrong_2FA_code_shows_error_message()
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
}
