using Microsoft.Playwright;

namespace Catalog.E2ETests.Pages;

internal sealed class ScrumBacklogPage(IPage page)
{
    public ILocator BackLink => page.Locator(".back-link");
    public ILocator EditButton => page.GetByRole(AriaRole.Button, new() { Name = "Edit" });
    public ILocator DeleteButton => page.GetByRole(AriaRole.Button, new() { Name = "Delete" });
    public ILocator NewItemButton => page.GetByRole(AriaRole.Button, new() { Name = "New Item" });
    public ILocator DataTable => page.Locator(".data-table");
    public ILocator DataTableRows => page.Locator(".data-table tbody tr");
    public ILocator SearchInput => page.Locator(".search-input").First;
    public ILocator TypeSelect => page.Locator(".filters select").Nth(0);
    public ILocator PrioritySelect => page.Locator(".filters select").Nth(1);
    public ILocator SortSelect => page.Locator(".filters select").Last;
    public ILocator ResultsCount => page.Locator(".results-count");
    public ILocator WorkItemDialog => page.Locator(".modal, dialog[open]");

    public async Task GoToAsync(Guid id)
    {
        await page.GotoAsync($"/scrum/backlogs/{id}");
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    public async Task OpenCreateItemDialogAsync()
    {
        await NewItemButton.ClickAsync();
        await Assertions.Expect(WorkItemDialog).ToBeVisibleAsync(new() { Timeout = 5000 });
    }

    public async Task FillWorkItemDialogAsync(string title, string? type = null, string? priority = null)
    {
        var titleInput = WorkItemDialog.Locator("input[placeholder*='title'], input[placeholder*='Title']").First;
        await titleInput.FillAsync(title);

        if (type is not null)
        {
            var typeSelect = WorkItemDialog.Locator("select").Filter(new() { HasText = "Type" }).First;
            await typeSelect.SelectOptionAsync(new SelectOptionValue { Label = type });
        }

        if (priority is not null)
        {
            var prioritySelect = WorkItemDialog.Locator("select").Filter(new() { HasText = "Priority" }).First;
            await prioritySelect.SelectOptionAsync(new SelectOptionValue { Label = priority });
        }
    }

    public async Task SaveWorkItemDialogAsync()
    {
        await WorkItemDialog.GetByRole(AriaRole.Button, new() { Name = "Save" }).ClickAsync();
        await Assertions.Expect(WorkItemDialog).ToBeHiddenAsync(new() { Timeout = 5000 });
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    public async Task DeleteFirstItemAsync()
    {
        page.Dialog += (_, d) => d.AcceptAsync();
        await DataTableRows.First.GetByRole(AriaRole.Button).Last.ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    public async Task DeleteBacklogAsync()
    {
        page.Dialog += (_, d) => d.AcceptAsync();
        await DeleteButton.ClickAsync();
        await page.WaitForURLAsync(url => url.Contains("/scrum/") && !url.Contains("/backlogs/"), new() { Timeout = 8000 });
    }
}
