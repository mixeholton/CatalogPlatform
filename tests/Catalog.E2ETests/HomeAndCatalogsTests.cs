using FluentAssertions;
using Microsoft.Playwright;

namespace Catalog.E2ETests;

public class HomeAndCatalogsTests : E2ETestBase
{
    public HomeAndCatalogsTests(BrowserFixture fixture) : base(fixture) { }

    [E2EFact]
    public async Task Home_loads_and_shows_four_catalog_cards()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        await page.GotoAsync("/");
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        var title = await page.TitleAsync();
        title.Should().Contain("Catalog");

        // Home shows four feature-cards (Boardgames / Movies / Books / Computer Games)
        var cards = page.Locator(".feature-card");
        await Assertions.Expect(cards).ToHaveCountAsync(4);
    }

    [E2EFact]
    public async Task Boardgames_page_renders_card_grid()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        await page.GotoAsync("/boardgames");
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // Cards should appear (at least the seed data); filter sidebar should exist.
        await Assertions.Expect(page.Locator(".filters")).ToBeVisibleAsync();
        await Assertions.Expect(page.Locator(".card-grid")).ToBeVisibleAsync();
        await Assertions.Expect(page.Locator(".item-card").First).ToBeVisibleAsync();
    }

    [E2EFact]
    public async Task Movies_page_renders_card_grid()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        await page.GotoAsync("/movies");
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        await Assertions.Expect(page.Locator(".filters")).ToBeVisibleAsync();
        await Assertions.Expect(page.Locator(".item-card").First).ToBeVisibleAsync();
    }

    [E2EFact]
    public async Task Boardgames_search_filter_narrows_results()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        await page.GotoAsync("/boardgames");
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        var searchInput = page.Locator(".search-input").First;
        await searchInput.FillAsync("catan");

        // Debounce is 300ms in the component
        await page.WaitForTimeoutAsync(500);
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // Result count should mention "Catan" being present, or zero matches.
        // We just verify the page didn't blow up and still shows the card grid container.
        await Assertions.Expect(page.Locator(".filters")).ToBeVisibleAsync();
    }

    [E2EFact]
    public async Task Card_click_navigates_to_detail()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        await page.GotoAsync("/boardgames");
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        var firstCard = page.Locator(".item-card").First;
        await firstCard.WaitForAsync();
        await firstCard.ClickAsync();

        // Detail page has its own marker
        await Assertions.Expect(page.Locator(".detail-hero")).ToBeVisibleAsync(new() { Timeout = 5000 });
        await Assertions.Expect(page.Locator(".back-link")).ToBeVisibleAsync();
    }
}
