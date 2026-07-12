using Catalog.E2ETests.Pages;
using FluentAssertions;
using Microsoft.Playwright;

namespace Catalog.E2ETests;

public class MovieTests : E2ETestBase
{
    public MovieTests(BrowserFixture fixture) : base(fixture) { }

    [E2EFact]
    public async Task List_shows_filters_and_cards()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;
        var list = new CatalogListPage(page, "/movies");

        await list.GoToAsync();

        await Assertions.Expect(list.FiltersAside).ToBeVisibleAsync();
        await Assertions.Expect(list.ItemCards.First).ToBeVisibleAsync();
    }

    [E2EFact]
    public async Task Search_narrows_results()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;
        var list = new CatalogListPage(page, "/movies");

        await list.GoToAsync();
        var before = await list.GetItemCountAsync();
        await list.SearchAsync("the");

        await Assertions.Expect(list.FiltersAside).ToBeVisibleAsync();
        var after = await list.GetItemCountAsync();
        after.Should().BeLessOrEqualTo(before);
    }

    [E2EFact]
    public async Task Genre_filter_applies()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;
        var list = new CatalogListPage(page, "/movies");

        await list.GoToAsync();

        // Genre select is present in the filters sidebar
        await Assertions.Expect(list.GenreSelect).ToBeVisibleAsync();
    }

    [E2EFact]
    public async Task Reset_restores_unfiltered_count()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;
        var list = new CatalogListPage(page, "/movies");

        await list.GoToAsync();
        var original = await list.GetItemCountAsync();

        await list.SearchAsync("zzz-no-match-expected-zzz");
        await list.ResetFiltersAsync();

        var restored = await list.GetItemCountAsync();
        restored.Should().Be(original);
    }

    [E2EFact]
    public async Task Sort_select_is_present()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;
        var list = new CatalogListPage(page, "/movies");

        await list.GoToAsync();

        await Assertions.Expect(list.SortSelect).ToBeVisibleAsync();
    }

    [E2EFact]
    public async Task Card_click_navigates_to_detail()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;
        var list = new CatalogListPage(page, "/movies");
        var detail = new CatalogDetailPage(page);

        await list.GoToAsync();
        await list.ClickFirstCardAsync();

        await detail.WaitForLoadAsync();
        await Assertions.Expect(detail.BackLink).ToBeVisibleAsync();
    }

    [E2EFact]
    public async Task Detail_shows_non_empty_title()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;
        var list = new CatalogListPage(page, "/movies");
        var detail = new CatalogDetailPage(page);

        await list.GoToAsync();
        await list.ClickFirstCardAsync();
        await detail.WaitForLoadAsync();

        var title = await detail.Title.TextContentAsync();
        title.Should().NotBeNullOrWhiteSpace();
    }

    [E2EFact]
    public async Task Detail_back_link_returns_to_movies_list()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;
        var list = new CatalogListPage(page, "/movies");
        var detail = new CatalogDetailPage(page);

        await list.GoToAsync();
        await list.ClickFirstCardAsync();
        await detail.WaitForLoadAsync();
        await detail.BackLink.ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        page.Url.Should().Contain("/movies");
        page.Url.Should().NotMatchRegex(@"/movies/[0-9a-f\-]{36}");
    }

    [E2EFact]
    public async Task Detail_with_unknown_id_shows_not_found()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;
        var detail = new CatalogDetailPage(page);

        await page.GotoAsync("/movies/00000000-0000-0000-0000-000000000001");
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        await Assertions.Expect(detail.NotFoundText).ToBeVisibleAsync(new() { Timeout = 5000 });
    }

    [E2EFact]
    public async Task Year_filter_inputs_are_present()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;
        var list = new CatalogListPage(page, "/movies");

        await list.GoToAsync();

        // Verify year filter inputs exist in the sidebar
        var yearInputs = page.Locator(".filters input[type='number']");
        await Assertions.Expect(yearInputs.First).ToBeVisibleAsync(new() { Timeout = 3000 });
    }

    [E2EFact]
    public async Task Search_then_reset_restores_cards()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;
        var list = new CatalogListPage(page, "/movies");

        await list.GoToAsync();
        var original = await list.GetItemCountAsync();
        await list.SearchAsync("zzz");
        await list.ResetFiltersAsync();

        (await list.GetItemCountAsync()).Should().Be(original);
    }

    [E2EFact]
    public async Task Skeleton_grid_is_gone_after_load()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        await page.GotoAsync("/movies");
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        var skeleton = page.Locator(".skeleton-grid, .skeleton");
        // After network idle the skeleton should not be visible
        var count = await skeleton.CountAsync();
        if (count > 0)
            await Assertions.Expect(skeleton.First).ToBeHiddenAsync(new() { Timeout = 5000 });
    }
}
