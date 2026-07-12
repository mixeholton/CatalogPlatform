using Microsoft.Playwright;

namespace Catalog.E2ETests.Pages;

internal sealed class LoginPage(IPage page)
{
    public ILocator EmailInput => page.GetByPlaceholder("admin@catalog.local");
    public ILocator PasswordInput => page.GetByPlaceholder("Admin#12345");
    public ILocator SignInButton => page.GetByRole(AriaRole.Button, new() { Name = "Sign in" });
    public ILocator TwoFactorInput => page.GetByPlaceholder("000000");
    public ILocator VerifyButton => page.GetByRole(AriaRole.Button, new() { Name = "Verify and sign in" });
    public ILocator ErrorLocator => page.Locator(".error");
    public ILocator CheckYourEmailHeading => page.GetByText("Check your email");

    public async Task GoToAsync()
    {
        await page.GotoAsync("/login");
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    public async Task FillCredentialsAsync(string email, string password)
    {
        await EmailInput.FillAsync(email);
        await PasswordInput.FillAsync(password);
    }

    public async Task SubmitCredentialsAsync()
    {
        await SignInButton.ClickAsync();
    }

    public async Task FillAndSubmitTwoFactorAsync(string code)
    {
        await TwoFactorInput.FillAsync(code);
        await VerifyButton.ClickAsync();
    }
}
