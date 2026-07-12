using Catalog.E2ETests.Pages;
using FluentAssertions;
using Microsoft.Playwright;

namespace Catalog.E2ETests;

public class ScrumBoardTests : E2ETestBase
{
    public ScrumBoardTests(BrowserFixture fixture) : base(fixture) { }

    private async Task<ScrumBoardPage> SetupBoardAsync(IPage page)
    {
        var id = Guid.NewGuid().ToString("N")[..6].ToUpper();
        var repos = new ScrumRepositoriesPage(page);
        var detail = new ScrumRepositoryDetailPage(page);

        await AuthHelper.SignInAsAdminAsync(page);
        await repos.GoToAsync();
        await repos.CreateRepositoryAsync($"E2E Board {id}", $"BD-{id}");
        await detail.ClickTabAsync("Boards");
        await detail.CreateBoardAsync("Main Board");

        return new ScrumBoardPage(page);
    }

    [E2EFact]
    public async Task Board_page_loads_with_kanban_columns()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        var board = await SetupBoardAsync(page);

        await Assertions.Expect(board.KanbanBoard).ToBeVisibleAsync(new() { Timeout = 5000 });
        var columnCount = await board.KanbanColumns.CountAsync();
        columnCount.Should().BeGreaterThan(0);
    }

    [E2EFact]
    public async Task Back_link_is_visible()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        var board = await SetupBoardAsync(page);

        await Assertions.Expect(board.BackLink).ToBeVisibleAsync();
    }

    [E2EFact]
    public async Task Edit_button_is_visible()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        var board = await SetupBoardAsync(page);

        await Assertions.Expect(board.EditButton).ToBeVisibleAsync();
    }

    [E2EFact]
    public async Task Edit_columns_button_is_visible()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        var board = await SetupBoardAsync(page);

        await Assertions.Expect(board.EditColumnsButton).ToBeVisibleAsync();
    }

    [E2EFact]
    public async Task New_item_button_opens_dialog()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        var board = await SetupBoardAsync(page);

        await board.OpenCreateItemDialogAsync();
        await Assertions.Expect(board.WorkItemDialog).ToBeVisibleAsync();
        await board.CloseDialogAsync();
    }

    [E2EFact]
    public async Task Search_input_is_present()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        var board = await SetupBoardAsync(page);

        await Assertions.Expect(board.SearchInput).ToBeVisibleAsync();
    }

    [E2EFact]
    public async Task Type_filter_select_is_present()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        var board = await SetupBoardAsync(page);

        await Assertions.Expect(board.TypeSelect).ToBeVisibleAsync();
    }

    [E2EFact]
    public async Task Priority_filter_select_is_present()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        var board = await SetupBoardAsync(page);

        await Assertions.Expect(board.PrioritySelect).ToBeVisibleAsync();
    }

    [E2EFact]
    public async Task Back_link_returns_to_repository_detail()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        var board = await SetupBoardAsync(page);
        await board.BackLink.ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        page.Url.Should().MatchRegex(@"/scrum/[0-9a-f\-]{36}$");
    }

    [E2EFact]
    public async Task Delete_board_returns_to_repository()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        var board = await SetupBoardAsync(page);
        await board.DeleteAsync();

        page.Url.Should().MatchRegex(@"/scrum/[0-9a-f\-]{36}$");
    }
}
