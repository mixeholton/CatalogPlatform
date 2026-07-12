using Catalog.E2ETests.Pages;
using FluentAssertions;
using Microsoft.Playwright;

namespace Catalog.E2ETests;

public class ScrumRepositoryTests : E2ETestBase
{
    public ScrumRepositoryTests(BrowserFixture fixture) : base(fixture) { }

    [E2EFact]
    public async Task List_page_renders_after_login()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;
        var repos = new ScrumRepositoriesPage(page);

        await AuthHelper.SignInAsAdminAsync(page);
        await repos.GoToAsync();

        // Empty state or cards — both are valid
        var cards = repos.RepositoryCards;
        var hasCards = await cards.CountAsync() > 0;
        if (!hasCards)
            await Assertions.Expect(page.GetByText("No repositories")).ToBeVisibleAsync(new() { Timeout = 3000 });
    }

    [E2EFact]
    public async Task Create_repository_navigates_to_detail_page()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;
        var repos = new ScrumRepositoriesPage(page);

        await AuthHelper.SignInAsAdminAsync(page);
        await repos.GoToAsync();
        await repos.CreateRepositoryAsync("E2E Repo", "E2E-REPO");

        page.Url.Should().MatchRegex(@"/scrum/[0-9a-f\-]{36}");
    }

    [E2EFact]
    public async Task Detail_page_shows_four_tabs()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;
        var repos = new ScrumRepositoriesPage(page);
        var detail = new ScrumRepositoryDetailPage(page);

        await AuthHelper.SignInAsAdminAsync(page);
        await repos.GoToAsync();
        await repos.CreateRepositoryAsync("E2E TabTest", "E2E-TABS");

        await Assertions.Expect(detail.BacklogsTab).ToBeVisibleAsync(new() { Timeout = 5000 });
        await Assertions.Expect(detail.BoardsTab).ToBeVisibleAsync();
        await Assertions.Expect(detail.WorkItemsTab).ToBeVisibleAsync();
        await Assertions.Expect(detail.TimelineTab).ToBeVisibleAsync();
    }

    [E2EFact]
    public async Task Edit_repository_updates_name()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;
        var repos = new ScrumRepositoriesPage(page);
        var detail = new ScrumRepositoryDetailPage(page);

        await AuthHelper.SignInAsAdminAsync(page);
        await repos.GoToAsync();
        await repos.CreateRepositoryAsync("E2E EditTest", "E2E-EDIT");

        await detail.EditButton.ClickAsync();
        await detail.EditNameInput.FillAsync("E2E EditTest Updated");
        await detail.SaveButton.ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        await Assertions.Expect(page.GetByText("E2E EditTest Updated")).ToBeVisibleAsync(new() { Timeout = 5000 });
    }

    [E2EFact]
    public async Task Delete_repository_returns_to_list()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;
        var repos = new ScrumRepositoriesPage(page);
        var detail = new ScrumRepositoryDetailPage(page);

        await AuthHelper.SignInAsAdminAsync(page);
        await repos.GoToAsync();
        await repos.CreateRepositoryAsync("E2E DeleteTest", "E2E-DEL");
        await detail.DeleteAsync();

        page.Url.Should().EndWith("/scrum");
    }

    [E2EFact]
    public async Task Admin_all_users_checkbox_is_visible()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;
        var repos = new ScrumRepositoriesPage(page);

        await AuthHelper.SignInAsAdminAsync(page);
        await repos.GoToAsync();

        // Admin sees the "Show all users" checkbox
        await Assertions.Expect(repos.AllUsersCheckbox).ToBeVisibleAsync(new() { Timeout = 3000 });
    }

    [E2EFact]
    public async Task Search_input_is_present()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;
        var repos = new ScrumRepositoriesPage(page);

        await AuthHelper.SignInAsAdminAsync(page);
        await repos.GoToAsync();

        await Assertions.Expect(repos.SearchInput).ToBeVisibleAsync();
    }

    [E2EFact]
    public async Task New_repository_button_is_visible()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;
        var repos = new ScrumRepositoriesPage(page);

        await AuthHelper.SignInAsAdminAsync(page);
        await repos.GoToAsync();

        await Assertions.Expect(repos.NewRepositoryButton).ToBeVisibleAsync();
    }

    [E2EFact]
    public async Task Backlogs_tab_shows_after_creating_backlog()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;
        var repos = new ScrumRepositoriesPage(page);
        var detail = new ScrumRepositoryDetailPage(page);

        await AuthHelper.SignInAsAdminAsync(page);
        await repos.GoToAsync();
        await repos.CreateRepositoryAsync("E2E BacklogTab", "E2E-BT");
        var repoUrl = page.Url;
        await detail.CreateBacklogAsync("Sprint 1");

        await page.GotoAsync(repoUrl);
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await detail.ClickTabAsync("Backlogs");

        await Assertions.Expect(detail.BacklogCards.First).ToBeVisibleAsync(new() { Timeout = 5000 });
    }

    [E2EFact]
    public async Task Boards_tab_shows_after_creating_board()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;
        var repos = new ScrumRepositoriesPage(page);
        var detail = new ScrumRepositoryDetailPage(page);

        await AuthHelper.SignInAsAdminAsync(page);
        await repos.GoToAsync();
        await repos.CreateRepositoryAsync("E2E BoardTab", "E2E-BTAB");

        var repoUrl = page.Url;
        await detail.ClickTabAsync("Boards");
        await detail.CreateBoardAsync("Main Board");

        await page.GotoAsync(repoUrl);
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await detail.ClickTabAsync("Boards");

        await Assertions.Expect(detail.BacklogCards.First).ToBeVisibleAsync(new() { Timeout = 5000 });
    }
}
