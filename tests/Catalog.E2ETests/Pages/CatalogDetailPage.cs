using Microsoft.Playwright;

namespace Catalog.E2ETests.Pages;

internal sealed class CatalogDetailPage(IPage page)
{
    public ILocator DetailHero => page.Locator(".detail-hero");
    public ILocator BackLink => page.Locator(".back-link");
    public ILocator Title => page.Locator(".detail-hero h1");
    public ILocator Facts => page.Locator(".fact");
    public ILocator NotFoundText => page.GetByText("Not found");

    public async Task WaitForLoadAsync()
    {
        await Assertions.Expect(DetailHero).ToBeVisibleAsync(new() { Timeout = 5000 });
    }
}
