using Microsoft.Playwright;

namespace Catalog.E2ETests.Pages;

internal sealed class ScrumBoardPage(IPage page)
{
    public ILocator BackLink => page.Locator(".back-link");
    public ILocator EditButton => page.GetByRole(AriaRole.Button, new() { Name = "Edit" });
    public ILocator EditColumnsButton => page.GetByRole(AriaRole.Button, new() { Name = "Edit columns" });
    public ILocator DeleteButton => page.GetByRole(AriaRole.Button, new() { Name = "Delete" });
    public ILocator NewItemButton => page.GetByRole(AriaRole.Button, new() { Name = "New Item" });
    public ILocator KanbanBoard => page.Locator(".kanban");
    public ILocator KanbanColumns => page.Locator(".kanban-col");
    public ILocator BoardColumnEditorRows => page.Locator(".column-editor-row");
    public ILocator SearchInput => page.Locator(".search-input").First;
    public ILocator TypeSelect => page.Locator(".filters select").Nth(0);
    public ILocator PrioritySelect => page.Locator(".filters select").Nth(1);
    public ILocator WorkItemDialog => page.Locator(".modal, dialog[open]");

    public async Task GoToAsync(Guid id)
    {
        await page.GotoAsync($"/scrum/boards/{id}");
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    public ILocator GetColumnByName(string name) =>
        page.Locator(".kanban-col").Filter(new() { HasText = name });

    public ILocator GetCardsInColumn(string columnName) =>
        GetColumnByName(columnName).Locator(".kanban-card");

    public ILocator WipIndicator(string columnName) =>
        GetColumnByName(columnName).Locator(".wip");

    public ILocator WipOverIndicator(string columnName) =>
        GetColumnByName(columnName).Locator(".wip.over");

    public async Task MoveCardToColumnAsync(string cardTitle, string targetColumnName)
    {
        var card = page.Locator(".kanban-card").Filter(new() { HasText = cardTitle });
        var moveSelect = card.Locator(".move-select, select").First;
        await moveSelect.SelectOptionAsync(new SelectOptionValue { Label = targetColumnName });
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    public async Task OpenCreateItemDialogAsync()
    {
        await NewItemButton.ClickAsync();
        await Assertions.Expect(WorkItemDialog).ToBeVisibleAsync(new() { Timeout = 5000 });
    }

    public async Task CloseDialogAsync()
    {
        await page.GetByRole(AriaRole.Button, new() { Name = "Cancel" }).ClickAsync();
        await Assertions.Expect(WorkItemDialog).ToBeHiddenAsync(new() { Timeout = 5000 });
    }

    public async Task DeleteAsync()
    {
        page.Dialog += (_, d) => d.AcceptAsync();
        await DeleteButton.ClickAsync();
        await page.WaitForURLAsync(url => url.Contains("/scrum/") && !url.Contains("/boards/"), new() { Timeout = 8000 });
    }
}
