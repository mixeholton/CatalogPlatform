using Microsoft.Playwright;

namespace Catalog.E2ETests.Pages;

internal sealed class HomePage(IPage page)
{
    public ILocator FeatureCards => page.Locator(".feature-card");

    public async Task GoToAsync()
    {
        await page.GotoAsync("/");
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    public async Task ClickCardByTextAsync(string text)
    {
        await page.Locator(".feature-card").Filter(new() { HasText = text }).ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }
}
