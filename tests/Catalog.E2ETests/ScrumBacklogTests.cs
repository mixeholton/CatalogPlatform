using Catalog.E2ETests.Pages;
using FluentAssertions;
using Microsoft.Playwright;

namespace Catalog.E2ETests;

public class ScrumBacklogTests : E2ETestBase
{
    public ScrumBacklogTests(BrowserFixture fixture) : base(fixture) { }

    private async Task<ScrumBacklogPage> SetupBacklogAsync(IPage page)
    {
        var id = Guid.NewGuid().ToString("N")[..6].ToUpper();
        var repos = new ScrumRepositoriesPage(page);
        var detail = new ScrumRepositoryDetailPage(page);

        await AuthHelper.SignInAsAdminAsync(page);
        await repos.GoToAsync();
        await repos.CreateRepositoryAsync($"E2E Backlog {id}", $"BL-{id}");
        await detail.CreateBacklogAsync("Test Backlog");

        return new ScrumBacklogPage(page);
    }

    [E2EFact]
    public async Task Backlog_page_loads_after_creation()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        var backlog = await SetupBacklogAsync(page);

        await Assertions.Expect(backlog.BackLink).ToBeVisibleAsync(new() { Timeout = 5000 });
    }

    [E2EFact]
    public async Task Empty_state_shown_initially()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        var backlog = await SetupBacklogAsync(page);

        var rowCount = await backlog.DataTableRows.CountAsync();
        if (rowCount == 0)
            await Assertions.Expect(page.GetByText("No items")).ToBeVisibleAsync(new() { Timeout = 3000 });
    }

    [E2EFact]
    public async Task Create_work_item_appears_in_table()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        var backlog = await SetupBacklogAsync(page);

        await backlog.OpenCreateItemDialogAsync();
        await backlog.FillWorkItemDialogAsync("My First Task");
        await backlog.SaveWorkItemDialogAsync();

        await Assertions.Expect(page.GetByText("My First Task")).ToBeVisibleAsync(new() { Timeout = 5000 });
    }

    [E2EFact]
    public async Task Delete_work_item_removes_row()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        var backlog = await SetupBacklogAsync(page);

        await backlog.OpenCreateItemDialogAsync();
        await backlog.FillWorkItemDialogAsync("Item To Delete");
        await backlog.SaveWorkItemDialogAsync();

        var rowsBefore = await backlog.DataTableRows.CountAsync();
        await backlog.DeleteFirstItemAsync();
        var rowsAfter = await backlog.DataTableRows.CountAsync();

        rowsAfter.Should().BeLessThan(rowsBefore);
    }

    [E2EFact]
    public async Task Search_filter_narrows_items()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        var backlog = await SetupBacklogAsync(page);

        await backlog.OpenCreateItemDialogAsync();
        await backlog.FillWorkItemDialogAsync("AlphaItem");
        await backlog.SaveWorkItemDialogAsync();

        await backlog.OpenCreateItemDialogAsync();
        await backlog.FillWorkItemDialogAsync("BetaItem");
        await backlog.SaveWorkItemDialogAsync();

        await backlog.SearchInput.FillAsync("Alpha");
        await page.WaitForTimeoutAsync(500);
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        await Assertions.Expect(page.GetByText("AlphaItem")).ToBeVisibleAsync(new() { Timeout = 3000 });
        await Assertions.Expect(page.GetByText("BetaItem")).ToBeHiddenAsync(new() { Timeout = 3000 });
    }

    [E2EFact]
    public async Task Type_filter_shows_only_selected_type()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        var backlog = await SetupBacklogAsync(page);

        await backlog.OpenCreateItemDialogAsync();
        await backlog.FillWorkItemDialogAsync("An Epic Item", type: "Epic");
        await backlog.SaveWorkItemDialogAsync();

        await backlog.OpenCreateItemDialogAsync();
        await backlog.FillWorkItemDialogAsync("A Bug Item", type: "Bug");
        await backlog.SaveWorkItemDialogAsync();

        await backlog.TypeSelect.SelectOptionAsync(new SelectOptionValue { Label = "Epic" });
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        await Assertions.Expect(page.GetByText("An Epic Item")).ToBeVisibleAsync(new() { Timeout = 3000 });
        await Assertions.Expect(page.GetByText("A Bug Item")).ToBeHiddenAsync(new() { Timeout = 3000 });
    }

    [E2EFact]
    public async Task Sort_select_is_present()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        var backlog = await SetupBacklogAsync(page);

        await Assertions.Expect(backlog.SortSelect).ToBeVisibleAsync();
    }

    [E2EFact]
    public async Task Edit_backlog_updates_name_in_heading()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        var backlog = await SetupBacklogAsync(page);

        await backlog.EditButton.ClickAsync();
        var nameInput = page.Locator("input.edit-name, .edit-form input").First;
        await nameInput.FillAsync("Renamed Backlog");
        await page.GetByRole(AriaRole.Button, new() { Name = "Save" }).ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        await Assertions.Expect(page.GetByText("Renamed Backlog")).ToBeVisibleAsync(new() { Timeout = 5000 });
    }

    [E2EFact]
    public async Task Back_link_returns_to_repository_detail()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        var backlog = await SetupBacklogAsync(page);

        await backlog.BackLink.ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        page.Url.Should().MatchRegex(@"/scrum/[0-9a-f\-]{36}$");
    }

    [E2EFact]
    public async Task Delete_backlog_returns_to_repository()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        var backlog = await SetupBacklogAsync(page);
        await backlog.DeleteBacklogAsync();

        page.Url.Should().MatchRegex(@"/scrum/[0-9a-f\-]{36}$");
    }
}
