using Catalog.E2ETests.Pages;
using FluentAssertions;
using Microsoft.Playwright;

namespace Catalog.E2ETests;

public class ErrorHandlingTests : E2ETestBase
{
    private const string FakeGuid = "00000000-0000-0000-0000-000000000001";

    public ErrorHandlingTests(BrowserFixture fixture) : base(fixture) { }

    [E2EFact]
    public async Task Boardgame_detail_with_unknown_id_shows_not_found()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;
        var detail = new CatalogDetailPage(page);

        await page.GotoAsync($"/boardgames/{FakeGuid}");
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        await Assertions.Expect(detail.NotFoundText).ToBeVisibleAsync(new() { Timeout = 5000 });
    }

    [E2EFact]
    public async Task Movie_detail_with_unknown_id_shows_not_found()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;
        var detail = new CatalogDetailPage(page);

        await page.GotoAsync($"/movies/{FakeGuid}");
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        await Assertions.Expect(detail.NotFoundText).ToBeVisibleAsync(new() { Timeout = 5000 });
    }

    [E2EFact]
    public async Task Book_detail_with_unknown_id_shows_not_found()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;
        var detail = new CatalogDetailPage(page);

        await page.GotoAsync($"/books/{FakeGuid}");
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        await Assertions.Expect(detail.NotFoundText).ToBeVisibleAsync(new() { Timeout = 5000 });
    }

    [E2EFact]
    public async Task Computer_game_detail_with_unknown_id_shows_not_found()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;
        var detail = new CatalogDetailPage(page);

        await page.GotoAsync($"/computer-games/{FakeGuid}");
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        await Assertions.Expect(detail.NotFoundText).ToBeVisibleAsync(new() { Timeout = 5000 });
    }

    [E2EFact]
    public async Task Unauthenticated_navigation_to_scrum_redirects_to_login()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        // No sign-in — fresh isolated context
        await page.GotoAsync("/scrum");
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        page.Url.Should().Contain("/login");
    }

    [E2EFact]
    public async Task Login_with_wrong_password_shows_error_banner()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        await page.GotoAsync("/login");
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await page.GetByPlaceholder("admin@catalog.local").FillAsync("admin@catalog.local");
        await page.GetByPlaceholder("Admin#12345").FillAsync("not-the-password");
        await page.GetByRole(AriaRole.Button, new() { Name = "Sign in" }).ClickAsync();

        await Assertions.Expect(page.Locator(".error")).ToBeVisibleAsync(new() { Timeout = 5000 });
    }

    [E2EFact]
    public async Task Create_repository_with_empty_name_shows_validation_error()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;
        var repos = new ScrumRepositoriesPage(page);

        await AuthHelper.SignInAsAdminAsync(page);
        await repos.GoToAsync();
        await repos.NewRepositoryButton.ClickAsync();

        // Submit without filling name — create button or validation
        await repos.CreateButton.ClickAsync();

        // Either validation message or error banner
        var errorOrValidation = page.Locator(".error, .validation-message, [class*='error']");
        await Assertions.Expect(errorOrValidation.First).ToBeVisibleAsync(new() { Timeout = 5000 });
    }

    [E2EFact]
    public async Task Skeleton_grid_is_absent_after_catalog_loads()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        await page.GotoAsync("/boardgames");
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        var skeleton = page.Locator(".skeleton-grid, .skeleton");
        var count = await skeleton.CountAsync();
        if (count > 0)
            await Assertions.Expect(skeleton.First).ToBeHiddenAsync(new() { Timeout = 5000 });
    }
}
