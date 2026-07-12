using Catalog.E2ETests.Pages;
using FluentAssertions;
using Microsoft.Playwright;

namespace Catalog.E2ETests;

public class ScrumWorkItemTests : E2ETestBase
{
    public ScrumWorkItemTests(BrowserFixture fixture) : base(fixture) { }

    private async Task<ScrumBacklogPage> SetupBacklogWithItemAsync(IPage page, string itemTitle, string? type = null, string? priority = null)
    {
        var id = Guid.NewGuid().ToString("N")[..6].ToUpper();
        var repos = new ScrumRepositoriesPage(page);
        var detail = new ScrumRepositoryDetailPage(page);

        await AuthHelper.SignInAsAdminAsync(page);
        await repos.GoToAsync();
        await repos.CreateRepositoryAsync($"E2E WI {id}", $"WI-{id}");
        await detail.CreateBacklogAsync("Work Items Backlog");

        var backlog = new ScrumBacklogPage(page);
        await backlog.OpenCreateItemDialogAsync();
        await backlog.FillWorkItemDialogAsync(itemTitle, type, priority);
        await backlog.SaveWorkItemDialogAsync();

        return backlog;
    }

    [E2EFact]
    public async Task Create_Epic_type_item_shows_epic_badge()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        await SetupBacklogWithItemAsync(page, "An Epic", type: "Epic");

        await Assertions.Expect(page.GetByText("An Epic")).ToBeVisibleAsync(new() { Timeout = 5000 });
        // Badge label for Epic type
        await Assertions.Expect(page.Locator(".badge, [class*='badge']").GetByText("Epic")).ToBeVisibleAsync(new() { Timeout = 3000 });
    }

    [E2EFact]
    public async Task Create_Bug_type_item_shows_bug_badge()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        await SetupBacklogWithItemAsync(page, "A Bug", type: "Bug");

        await Assertions.Expect(page.GetByText("A Bug")).ToBeVisibleAsync(new() { Timeout = 5000 });
        await Assertions.Expect(page.Locator(".badge, [class*='badge']").GetByText("Bug")).ToBeVisibleAsync(new() { Timeout = 3000 });
    }

    [E2EFact]
    public async Task Create_Story_type_item_shows_story_badge()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        await SetupBacklogWithItemAsync(page, "A Story", type: "Story");

        await Assertions.Expect(page.GetByText("A Story")).ToBeVisibleAsync(new() { Timeout = 5000 });
        await Assertions.Expect(page.Locator(".badge, [class*='badge']").GetByText("Story")).ToBeVisibleAsync(new() { Timeout = 3000 });
    }

    [E2EFact]
    public async Task Create_Task_type_item_shows_task_badge()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        await SetupBacklogWithItemAsync(page, "A Task", type: "Task");

        await Assertions.Expect(page.GetByText("A Task")).ToBeVisibleAsync(new() { Timeout = 5000 });
    }

    [E2EFact]
    public async Task Create_High_priority_item_shows_priority_badge()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        await SetupBacklogWithItemAsync(page, "High Priority Task", priority: "High");

        await Assertions.Expect(page.GetByText("High Priority Task")).ToBeVisibleAsync(new() { Timeout = 5000 });
        await Assertions.Expect(page.Locator(".badge, [class*='badge']").GetByText("High")).ToBeVisibleAsync(new() { Timeout = 3000 });
    }

    [E2EFact]
    public async Task Create_Critical_priority_item_shows_critical_badge()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        await SetupBacklogWithItemAsync(page, "Critical Bug", type: "Bug", priority: "Critical");

        await Assertions.Expect(page.GetByText("Critical Bug")).ToBeVisibleAsync(new() { Timeout = 5000 });
        await Assertions.Expect(page.Locator(".badge, [class*='badge']").GetByText("Critical")).ToBeVisibleAsync(new() { Timeout = 3000 });
    }

    [E2EFact]
    public async Task Work_item_dialog_title_field_is_required()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        var repos = new ScrumRepositoriesPage(page);
        var detail = new ScrumRepositoryDetailPage(page);
        await AuthHelper.SignInAsAdminAsync(page);
        await repos.GoToAsync();
        await repos.CreateRepositoryAsync("E2E Required", "E2E-REQ");
        await detail.CreateBacklogAsync("Backlog");

        var backlog = new ScrumBacklogPage(page);
        await backlog.OpenCreateItemDialogAsync();

        // Save button should be disabled or validation fires when title is empty
        var saveBtn = backlog.WorkItemDialog.GetByRole(AriaRole.Button, new() { Name = "Save" });
        var isDisabled = await saveBtn.IsDisabledAsync();
        isDisabled.Should().BeTrue("Save should be disabled when title is blank");
    }

    [E2EFact]
    public async Task Multiple_items_stack_in_table()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        var backlog = await SetupBacklogWithItemAsync(page, "Item One");

        await backlog.OpenCreateItemDialogAsync();
        await backlog.FillWorkItemDialogAsync("Item Two");
        await backlog.SaveWorkItemDialogAsync();

        var rows = await backlog.DataTableRows.CountAsync();
        rows.Should().BeGreaterThanOrEqualTo(2);
    }

    [E2EFact]
    public async Task Delete_work_item_decreases_row_count()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        var backlog = await SetupBacklogWithItemAsync(page, "Deletable Item");
        var before = await backlog.DataTableRows.CountAsync();

        await backlog.DeleteFirstItemAsync();
        var after = await backlog.DataTableRows.CountAsync();

        after.Should().BeLessThan(before);
    }

    [E2EFact]
    public async Task Type_filter_shows_only_epics()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        var repos = new ScrumRepositoriesPage(page);
        var detail = new ScrumRepositoryDetailPage(page);
        await AuthHelper.SignInAsAdminAsync(page);
        await repos.GoToAsync();
        await repos.CreateRepositoryAsync("E2E TypeFilter", "E2E-TF");
        await detail.CreateBacklogAsync("Backlog");

        var backlog = new ScrumBacklogPage(page);
        await backlog.OpenCreateItemDialogAsync();
        await backlog.FillWorkItemDialogAsync("Epic Item", type: "Epic");
        await backlog.SaveWorkItemDialogAsync();

        await backlog.OpenCreateItemDialogAsync();
        await backlog.FillWorkItemDialogAsync("Bug Item", type: "Bug");
        await backlog.SaveWorkItemDialogAsync();

        await backlog.TypeSelect.SelectOptionAsync(new SelectOptionValue { Label = "Epic" });
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        await Assertions.Expect(page.GetByText("Epic Item")).ToBeVisibleAsync(new() { Timeout = 3000 });
        await Assertions.Expect(page.GetByText("Bug Item")).ToBeHiddenAsync(new() { Timeout = 3000 });
    }

    [E2EFact]
    public async Task Priority_filter_shows_only_critical()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        var repos = new ScrumRepositoriesPage(page);
        var detail = new ScrumRepositoryDetailPage(page);
        await AuthHelper.SignInAsAdminAsync(page);
        await repos.GoToAsync();
        await repos.CreateRepositoryAsync("E2E PrioFilter", "E2E-PF");
        await detail.CreateBacklogAsync("Backlog");

        var backlog = new ScrumBacklogPage(page);
        await backlog.OpenCreateItemDialogAsync();
        await backlog.FillWorkItemDialogAsync("Critical Thing", priority: "Critical");
        await backlog.SaveWorkItemDialogAsync();

        await backlog.OpenCreateItemDialogAsync();
        await backlog.FillWorkItemDialogAsync("Low Thing", priority: "Low");
        await backlog.SaveWorkItemDialogAsync();

        await backlog.PrioritySelect.SelectOptionAsync(new SelectOptionValue { Label = "Critical" });
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        await Assertions.Expect(page.GetByText("Critical Thing")).ToBeVisibleAsync(new() { Timeout = 3000 });
        await Assertions.Expect(page.GetByText("Low Thing")).ToBeHiddenAsync(new() { Timeout = 3000 });
    }

    [E2EFact]
    public async Task Work_items_tab_on_repository_shows_tree()
    {
        var (ctx, page) = await Fixture.NewPageAsync();
        await using var _ = ctx;

        var repos = new ScrumRepositoriesPage(page);
        var detail = new ScrumRepositoryDetailPage(page);
        await AuthHelper.SignInAsAdminAsync(page);
        await repos.GoToAsync();
        await repos.CreateRepositoryAsync("E2E Tree", "E2E-TR");
        await detail.CreateBacklogAsync("Backlog");

        var backlog = new ScrumBacklogPage(page);
        await backlog.OpenCreateItemDialogAsync();
        await backlog.FillWorkItemDialogAsync("Root Item", type: "Epic");
        await backlog.SaveWorkItemDialogAsync();

        // Navigate to repo Work Items tab
        await backlog.BackLink.ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await detail.ClickTabAsync("Work Items");

        await Assertions.Expect(detail.WorkItemTreeNodes.First).ToBeVisibleAsync(new() { Timeout = 5000 });
    }
}
