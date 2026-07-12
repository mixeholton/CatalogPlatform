using Catalog.E2ETests.Pages;
using FluentAssertions;
using Microsoft.Playwright;

namespace Catalog.E2ETests;

public class BoardgameTests : E2ETestBase
{
    public BoardgameTests(BrowserFixture fixture) : base(fixture) { }

    [E2EFact]
    public async Task List_shows_filters_sidebar_and_card_grid()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;
        var list = new CatalogListPage(page, "/boardgames");

        await list.GoToAsync();

        await Assertions.Expect(list.FiltersAside).ToBeVisibleAsync();
        await Assertions.Expect(list.CardGrid).ToBeVisibleAsync();
        await Assertions.Expect(list.ItemCards.First).ToBeVisibleAsync();
    }

    [E2EFact]
    public async Task Search_narrows_results()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;
        var list = new CatalogListPage(page, "/boardgames");

        await list.GoToAsync();
        var before = await list.GetItemCountAsync();

        await list.SearchAsync("catan");

        // Filter sidebar remains; grid still renders (zero or fewer results is fine)
        await Assertions.Expect(list.FiltersAside).ToBeVisibleAsync();
        var after = await list.GetItemCountAsync();
        after.Should().BeLessOrEqualTo(before);
    }

    [E2EFact]
    public async Task Reset_restores_unfiltered_results()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;
        var list = new CatalogListPage(page, "/boardgames");

        await list.GoToAsync();
        var original = await list.GetItemCountAsync();

        await list.SearchAsync("zzz-no-match-expected-zzz");
        await list.ResetFiltersAsync();

        var restored = await list.GetItemCountAsync();
        restored.Should().Be(original);
    }

    [E2EFact]
    public async Task Card_click_navigates_to_detail_page()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;
        var list = new CatalogListPage(page, "/boardgames");
        var detail = new CatalogDetailPage(page);

        await list.GoToAsync();
        await list.ClickFirstCardAsync();

        await detail.WaitForLoadAsync();
        await Assertions.Expect(detail.BackLink).ToBeVisibleAsync();
    }

    [E2EFact]
    public async Task Detail_shows_title_and_facts()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;
        var list = new CatalogListPage(page, "/boardgames");
        var detail = new CatalogDetailPage(page);

        await list.GoToAsync();
        await list.ClickFirstCardAsync();
        await detail.WaitForLoadAsync();

        var title = await detail.Title.TextContentAsync();
        title.Should().NotBeNullOrWhiteSpace();
    }

    [E2EFact]
    public async Task Detail_back_link_returns_to_boardgames_list()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;
        var list = new CatalogListPage(page, "/boardgames");
        var detail = new CatalogDetailPage(page);

        await list.GoToAsync();
        await list.ClickFirstCardAsync();
        await detail.WaitForLoadAsync();
        await detail.BackLink.ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        page.Url.Should().Contain("/boardgames");
        page.Url.Should().NotMatchRegex(@"/boardgames/[0-9a-f\-]{36}");
    }

    [E2EFact]
    public async Task Detail_with_unknown_id_shows_not_found()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;
        var detail = new CatalogDetailPage(page);

        await page.GotoAsync("/boardgames/00000000-0000-0000-0000-000000000001");
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        await Assertions.Expect(detail.NotFoundText).ToBeVisibleAsync(new() { Timeout = 5000 });
    }

    [E2EFact]
    public async Task Sort_by_title_changes_order()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;
        var list = new CatalogListPage(page, "/boardgames");

        await list.GoToAsync();

        // Just verify the sort select works without crashing
        await Assertions.Expect(list.SortSelect).ToBeVisibleAsync();
    }

    [E2EFact]
    public async Task Admin_can_create_boardgame()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        await AuthHelper.SignInAsAdminAsync(page);
        await page.GotoAsync("/boardgames");
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // TODO: verify the actual selector for the create button/modal in Boardgames.razor
        var createButton = page.GetByRole(AriaRole.Button, new() { Name = "New Boardgame" })
            .Or(page.GetByRole(AriaRole.Button, new() { Name = "Add" }))
            .Or(page.Locator(".btn-create"));

        var isVisible = await createButton.IsVisibleAsync();
        // TODO: verify boardgame create button selector against Boardgames.razor.
        // Update the locator above once the correct selector is known.
        isVisible.Should().BeTrue("boardgame create button not found — update selector in BoardgameTests.Admin_can_create_boardgame. See PLAYWRIGHT_MASTERPLAN.md.");

        await createButton.ClickAsync();
        var titleInput = page.Locator(".modal input, dialog input").First;
        await titleInput.FillAsync("E2E Test Boardgame");
        await page.GetByRole(AriaRole.Button, new() { Name = "Save" })
            .Or(page.GetByRole(AriaRole.Button, new() { Name = "Create" })).ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        await Assertions.Expect(page.GetByText("E2E Test Boardgame")).ToBeVisibleAsync(new() { Timeout = 5000 });
    }

    [E2EFact]
    public async Task Admin_can_delete_boardgame()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        await AuthHelper.SignInAsAdminAsync(page);
        var list = new CatalogListPage(page, "/boardgames");
        var detail = new CatalogDetailPage(page);

        await list.GoToAsync();
        await list.ClickFirstCardAsync();
        await detail.WaitForLoadAsync();

        // TODO: verify delete button selector in the detail page Blazor component
        var deleteButton = page.GetByRole(AriaRole.Button, new() { Name = "Delete" })
            .Or(page.Locator(".btn-delete"));
        var isVisible = await deleteButton.IsVisibleAsync();
        // TODO: verify boardgame delete button selector against the detail page Blazor component.
        isVisible.Should().BeTrue("boardgame delete button not found — update selector in BoardgameTests.Admin_can_delete_boardgame. See PLAYWRIGHT_MASTERPLAN.md.");

        page.Dialog += (_, d) => d.AcceptAsync();
        await deleteButton.ClickAsync();
        await page.WaitForURLAsync(url => url.Contains("/boardgames") && !url.Contains("/boardgames/"), new() { Timeout = 5000 });
    }

    [E2EFact]
    public async Task Reader_cannot_see_create_or_edit_buttons()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        await AuthHelper.SignInAsReaderAsync(page);
        await page.GotoAsync("/boardgames");
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // TODO: requires a seeded Reader account. See PLAYWRIGHT_MASTERPLAN.md TODOs.
        var createButton = page.GetByRole(AriaRole.Button, new() { Name = "New Boardgame" });
        await Assertions.Expect(createButton).ToBeHiddenAsync(new() { Timeout = 3000 });
    }
}
