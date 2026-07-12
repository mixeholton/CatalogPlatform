using Microsoft.Playwright;

namespace Catalog.E2ETests.Pages;

// Generic catalog list page — reused for /boardgames, /movies, /books, /computer-games.
// CSS selectors are shared across all catalog list pages.
internal sealed class CatalogListPage(IPage page, string route)
{
    public ILocator FiltersAside => page.Locator(".filters");
    public ILocator CardGrid => page.Locator(".card-grid");
    public ILocator ItemCards => page.Locator(".item-card");
    public ILocator SearchInput => page.Locator(".search-input").First;
    public ILocator ResultsCount => page.Locator(".results-count");
    public ILocator ResetButton => page.Locator(".filters-clear");

    // Positional: sort is the first <select> in .filters, genre/platform second.
    // TODO: verify order against the actual Blazor filter sidebar component.
    public ILocator SortSelect => page.Locator(".filters select").Nth(0);
    public ILocator GenreSelect => page.Locator(".filters select").Nth(1);
    public ILocator PlatformSelect => page.Locator(".filters select").Nth(2);

    public async Task GoToAsync()
    {
        await page.GotoAsync(route);
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    public async Task SearchAsync(string term)
    {
        await SearchInput.FillAsync(term);
        await page.WaitForTimeoutAsync(500); // debounce is 300ms
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    public async Task ClearSearchAsync()
    {
        await SearchInput.FillAsync(string.Empty);
        await page.WaitForTimeoutAsync(500);
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    public async Task SelectSortAsync(string value)
    {
        await SortSelect.SelectOptionAsync(new SelectOptionValue { Label = value });
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    public async Task SelectGenreAsync(string value)
    {
        await GenreSelect.SelectOptionAsync(new SelectOptionValue { Label = value });
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    public async Task SelectPlatformAsync(string value)
    {
        await PlatformSelect.SelectOptionAsync(new SelectOptionValue { Label = value });
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    public async Task ClickFirstCardAsync()
    {
        await ItemCards.First.WaitForAsync();
        await ItemCards.First.ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    public async Task ResetFiltersAsync()
    {
        await ResetButton.ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    public async Task<int> GetItemCountAsync()
    {
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        return await ItemCards.CountAsync();
    }
}
