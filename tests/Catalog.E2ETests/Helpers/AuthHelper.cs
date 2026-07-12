using Microsoft.Playwright;

namespace Catalog.E2ETests;

internal static class AuthHelper
{
    public static async Task SignInAsAdminAsync(IPage page)
    {
        await page.GotoAsync("/login");
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        await page.GetByPlaceholder("admin@catalog.local").FillAsync("admin@catalog.local");
        await page.GetByPlaceholder("Admin#12345").FillAsync("Admin#12345");
        await page.GetByRole(AriaRole.Button, new() { Name = "Sign in" }).ClickAsync();

        await Assertions.Expect(page.GetByPlaceholder("000000")).ToBeVisibleAsync(new() { Timeout = 5000 });

        var code = await DevEmail.WaitForTwoFactorCodeAsync("admin@catalog.local");
        await page.GetByPlaceholder("000000").FillAsync(code);
        await page.GetByRole(AriaRole.Button, new() { Name = "Verify and sign in" }).ClickAsync();

        await page.WaitForURLAsync(url => !url.Contains("/login"), new() { Timeout = 8000 });
    }

    // Requires seed or prior registration of a User-role account.
    // Override via CATALOG_TEST_USER_EMAIL / CATALOG_TEST_USER_PASSWORD env vars.
    public static async Task SignInAsUserAsync(IPage page)
    {
        var email = Environment.GetEnvironmentVariable("CATALOG_TEST_USER_EMAIL") ?? "user@catalog.local";
        var password = Environment.GetEnvironmentVariable("CATALOG_TEST_USER_PASSWORD") ?? "User#12345";
        await SignInWithCredentialsAsync(page, email, password);
    }

    // Requires seed or prior registration of a Reader-role account.
    // Override via CATALOG_TEST_READER_EMAIL / CATALOG_TEST_READER_PASSWORD env vars.
    public static async Task SignInAsReaderAsync(IPage page)
    {
        var email = Environment.GetEnvironmentVariable("CATALOG_TEST_READER_EMAIL") ?? "reader@catalog.local";
        var password = Environment.GetEnvironmentVariable("CATALOG_TEST_READER_PASSWORD") ?? "Reader#12345";
        await SignInWithCredentialsAsync(page, email, password);
    }

    public static async Task SignOutAsync(IPage page)
    {
        await page.GetByRole(AriaRole.Button, new() { Name = "Log out" }).ClickAsync();
        await page.WaitForURLAsync(url => url.Contains("/login"), new() { Timeout = 5000 });
    }

    private static async Task SignInWithCredentialsAsync(IPage page, string email, string password)
    {
        await page.GotoAsync("/login");
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        await page.GetByPlaceholder("admin@catalog.local").FillAsync(email);
        await page.GetByPlaceholder("Admin#12345").FillAsync(password);
        await page.GetByRole(AriaRole.Button, new() { Name = "Sign in" }).ClickAsync();

        var twoFaInput = page.GetByPlaceholder("000000");
        var twoFaVisible = await twoFaInput.IsVisibleAsync();
        if (twoFaVisible)
        {
            var code = await DevEmail.WaitForTwoFactorCodeAsync(email);
            await twoFaInput.FillAsync(code);
            await page.GetByRole(AriaRole.Button, new() { Name = "Verify and sign in" }).ClickAsync();
        }

        await page.WaitForURLAsync(url => !url.Contains("/login"), new() { Timeout = 8000 });
    }
}
