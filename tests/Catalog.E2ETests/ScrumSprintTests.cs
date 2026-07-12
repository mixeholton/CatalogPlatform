using Catalog.E2ETests.Pages;
using FluentAssertions;
using Microsoft.Playwright;

namespace Catalog.E2ETests;

public class ScrumSprintTests : E2ETestBase
{
    public ScrumSprintTests(BrowserFixture fixture) : base(fixture) { }

    private async Task NavigateToTimelineTabAsync(IPage page)
    {
        var id = Guid.NewGuid().ToString("N")[..6].ToUpper();
        var repos = new ScrumRepositoriesPage(page);
        var detail = new ScrumRepositoryDetailPage(page);

        await AuthHelper.SignInAsAdminAsync(page);
        await repos.GoToAsync();
        await repos.CreateRepositoryAsync($"E2E Sprint {id}", $"SP-{id}");
        await detail.ClickTabAsync("Timeline");
    }

    [E2EFact]
    public async Task Timeline_tab_loads()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        await NavigateToTimelineTabAsync(page);

        // Either empty state or content
        var emptyState = page.GetByText("No sprints");
        var timeline = page.Locator(".timeline");
        var hasTimeline = await timeline.CountAsync() > 0;
        if (!hasTimeline)
            await Assertions.Expect(emptyState).ToBeVisibleAsync(new() { Timeout = 3000 });
    }

    [E2EFact]
    public async Task New_sprint_button_is_visible()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        await NavigateToTimelineTabAsync(page);

        var newSprintButton = page.GetByRole(AriaRole.Button, new() { Name = "New Sprint" });
        await Assertions.Expect(newSprintButton).ToBeVisibleAsync(new() { Timeout = 3000 });
    }

    [E2EFact]
    public async Task Create_sprint_appears_in_timeline()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        await NavigateToTimelineTabAsync(page);

        var newSprintButton = page.GetByRole(AriaRole.Button, new() { Name = "New Sprint" });
        await newSprintButton.ClickAsync();

        // Fill sprint form
        var nameInput = page.Locator(".inline-form input, .sprint-form input").First;
        await nameInput.FillAsync("Sprint 1");

        // Fill start/end dates (ISO format inputs)
        var dateInputs = page.Locator(".sprint-form input[type='date'], .inline-form input[type='date']");
        var dateCount = await dateInputs.CountAsync();
        if (dateCount >= 2)
        {
            await dateInputs.Nth(0).FillAsync("2026-07-01");
            await dateInputs.Nth(1).FillAsync("2026-07-14");
        }

        await page.GetByRole(AriaRole.Button, new() { Name = "Create" })
            .Or(page.GetByRole(AriaRole.Button, new() { Name = "Save" })).ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        await Assertions.Expect(page.GetByText("Sprint 1")).ToBeVisibleAsync(new() { Timeout = 5000 });
    }

    [E2EFact]
    public async Task Delete_sprint_removes_it_from_timeline()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        await NavigateToTimelineTabAsync(page);

        // Create a sprint to delete
        var newSprintButton = page.GetByRole(AriaRole.Button, new() { Name = "New Sprint" });
        await newSprintButton.ClickAsync();

        var nameInput = page.Locator(".inline-form input, .sprint-form input").First;
        await nameInput.FillAsync("Ephemeral Sprint");

        var dateInputs = page.Locator(".sprint-form input[type='date'], .inline-form input[type='date']");
        if (await dateInputs.CountAsync() >= 2)
        {
            await dateInputs.Nth(0).FillAsync("2026-07-01");
            await dateInputs.Nth(1).FillAsync("2026-07-14");
        }

        await page.GetByRole(AriaRole.Button, new() { Name = "Create" })
            .Or(page.GetByRole(AriaRole.Button, new() { Name = "Save" })).ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await Assertions.Expect(page.GetByText("Ephemeral Sprint")).ToBeVisibleAsync(new() { Timeout = 5000 });

        // Delete it
        page.Dialog += (_, d) => d.AcceptAsync();
        var deleteButton = page.Locator(".sprint-row, .timeline-sprint")
            .Filter(new() { HasText = "Ephemeral Sprint" })
            .GetByRole(AriaRole.Button, new() { Name = "Delete" });
        await deleteButton.ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        await Assertions.Expect(page.GetByText("Ephemeral Sprint")).ToBeHiddenAsync(new() { Timeout = 5000 });
    }

    [E2EFact]
    public async Task Today_marker_visible_when_sprint_spans_today()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        await NavigateToTimelineTabAsync(page);

        var newSprintButton = page.GetByRole(AriaRole.Button, new() { Name = "New Sprint" });
        await newSprintButton.ClickAsync();

        var nameInput = page.Locator(".inline-form input, .sprint-form input").First;
        await nameInput.FillAsync("Current Sprint");

        var dateInputs = page.Locator(".sprint-form input[type='date'], .inline-form input[type='date']");
        if (await dateInputs.CountAsync() >= 2)
        {
            // Spans today (2026-07-12)
            await dateInputs.Nth(0).FillAsync("2026-07-01");
            await dateInputs.Nth(1).FillAsync("2026-07-31");
        }

        await page.GetByRole(AriaRole.Button, new() { Name = "Create" })
            .Or(page.GetByRole(AriaRole.Button, new() { Name = "Save" })).ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // Today marker should appear on the timeline
        // TODO: verify .timeline-today-marker CSS class against the Blazor component
        var todayMarker = page.Locator(".timeline-today-marker, .today-marker, [data-today]");
        var count = await todayMarker.CountAsync();
        count.Should().BeGreaterThan(0, "today marker should be visible when a sprint spans today");
    }
}
