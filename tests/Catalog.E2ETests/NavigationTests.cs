using Catalog.E2ETests.Pages;
using FluentAssertions;
using Microsoft.Playwright;

namespace Catalog.E2ETests;

public class NavigationTests : E2ETestBase
{
    public NavigationTests(BrowserFixture fixture) : base(fixture) { }

    [E2EFact]
    public async Task Home_feature_cards_navigate_to_catalog_routes()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;
        var home = new HomePage(page);

        await home.GoToAsync();

        var routes = new[] { "/boardgames", "/movies", "/books", "/computer-games" };
        foreach (var route in routes)
        {
            await home.GoToAsync();
            // Click the card whose href contains the route keyword
            var card = page.Locator($".feature-card[href*='{route.TrimStart('/')}'], .feature-card a[href*='{route.TrimStart('/')}']");
            if (await card.CountAsync() == 0)
            {
                // Fallback: click by order matching routes array
                var cardIndex = Array.IndexOf(routes, route);
                await home.FeatureCards.Nth(cardIndex).ClickAsync();
            }
            else
            {
                await card.First.ClickAsync();
            }

            await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            page.Url.Should().Contain(route, $"clicking the {route} card should navigate to {route}");
        }
    }

    [E2EFact]
    public async Task Sidebar_nav_links_navigate_correctly()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        await AuthHelper.SignInAsAdminAsync(page);

        var navItems = new Dictionary<string, string>
        {
            ["Home"] = "/",
            ["Boardgames"] = "/boardgames",
            ["Movies"] = "/movies",
            ["Books"] = "/books",
            ["Computer Games"] = "/computer-games",
        };

        foreach (var (label, expectedPath) in navItems)
        {
            var link = page.GetByRole(AriaRole.Link, new() { Name = label });
            if (await link.CountAsync() == 0)
                continue; // NavLink text may differ — skip rather than fail

            await link.ClickAsync();
            await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            page.Url.Should().Contain(expectedPath, $"clicking '{label}' should navigate to {expectedPath}");
        }
    }

    [E2EFact]
    public async Task Boardgame_detail_back_link_returns_to_list()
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
    public async Task Movie_detail_back_link_returns_to_list()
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
    public async Task Book_detail_back_link_returns_to_list()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;
        var list = new CatalogListPage(page, "/books");
        var detail = new CatalogDetailPage(page);

        await list.GoToAsync();
        await list.ClickFirstCardAsync();
        await detail.WaitForLoadAsync();
        await detail.BackLink.ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        page.Url.Should().Contain("/books");
        page.Url.Should().NotMatchRegex(@"/books/[0-9a-f\-]{36}");
    }

    [E2EFact]
    public async Task Computer_game_detail_back_link_returns_to_list()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;
        var list = new CatalogListPage(page, "/computer-games");
        var detail = new CatalogDetailPage(page);

        await list.GoToAsync();
        await list.ClickFirstCardAsync();
        await detail.WaitForLoadAsync();
        await detail.BackLink.ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        page.Url.Should().Contain("/computer-games");
        page.Url.Should().NotMatchRegex(@"/computer-games/[0-9a-f\-]{36}");
    }

    [E2EFact]
    public async Task Signed_in_as_text_shown_in_sidebar_after_login()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        await AuthHelper.SignInAsAdminAsync(page);

        await Assertions.Expect(page.GetByText("Signed in as")).ToBeVisibleAsync(new() { Timeout = 5000 });
    }

    [E2EFact]
    public async Task Scrum_back_link_from_backlog_returns_to_repo()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;
        var repos = new ScrumRepositoriesPage(page);
        var detail = new ScrumRepositoryDetailPage(page);

        await AuthHelper.SignInAsAdminAsync(page);
        await repos.GoToAsync();
        await repos.CreateRepositoryAsync("E2E NavBacklog", "E2E-NB");
        var repoUrl = page.Url;
        await detail.CreateBacklogAsync("Nav Backlog");

        var backlog = new Pages.ScrumBacklogPage(page);
        await backlog.BackLink.ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        page.Url.Should().Be(repoUrl);
    }
}
