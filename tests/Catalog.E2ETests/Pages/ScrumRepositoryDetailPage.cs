using Microsoft.Playwright;

namespace Catalog.E2ETests.Pages;

internal sealed class ScrumRepositoryDetailPage(IPage page)
{
    public ILocator BacklogsTab => page.GetByRole(AriaRole.Tab, new() { Name = "Backlogs" });
    public ILocator BoardsTab => page.GetByRole(AriaRole.Tab, new() { Name = "Boards" });
    public ILocator WorkItemsTab => page.GetByRole(AriaRole.Tab, new() { Name = "Work Items" });
    public ILocator TimelineTab => page.GetByRole(AriaRole.Tab, new() { Name = "Timeline" });
    public ILocator EditButton => page.GetByRole(AriaRole.Button, new() { Name = "Edit" });
    public ILocator DeleteButton => page.GetByRole(AriaRole.Button, new() { Name = "Delete" });
    public ILocator NewBacklogButton => page.GetByRole(AriaRole.Button, new() { Name = "New Backlog" });
    public ILocator NewBoardButton => page.GetByRole(AriaRole.Button, new() { Name = "New Board" });
    public ILocator BacklogCards => page.Locator(".scrum-card");
    public ILocator WorkItemTreeNodes => page.Locator(".tree-node, .tree-item");
    public ILocator EditNameInput => page.Locator("input[placeholder*='name'], input.edit-name").First;
    public ILocator SaveButton => page.GetByRole(AriaRole.Button, new() { Name = "Save" });
    public ILocator CancelButton => page.GetByRole(AriaRole.Button, new() { Name = "Cancel" });

    public async Task GoToAsync(Guid id)
    {
        await page.GotoAsync($"/scrum/{id}");
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    public async Task ClickTabAsync(string name)
    {
        await page.GetByRole(AriaRole.Tab, new() { Name = name }).ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    public async Task CreateBacklogAsync(string name)
    {
        await NewBacklogButton.ClickAsync();
        var nameInput = page.Locator(".inline-form input").First;
        await nameInput.FillAsync(name);
        await page.Locator(".inline-form").GetByRole(AriaRole.Button, new() { Name = "Create" }).ClickAsync();
        await page.WaitForURLAsync(url => url.Contains("/scrum/backlogs/"), new() { Timeout = 8000 });
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    public async Task CreateBoardAsync(string name)
    {
        await NewBoardButton.ClickAsync();
        var nameInput = page.Locator(".inline-form input").First;
        await nameInput.FillAsync(name);
        await page.Locator(".inline-form").GetByRole(AriaRole.Button, new() { Name = "Create" }).ClickAsync();
        await page.WaitForURLAsync(url => url.Contains("/scrum/boards/"), new() { Timeout = 8000 });
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    public async Task DeleteAsync()
    {
        page.Dialog += (_, d) => d.AcceptAsync();
        await DeleteButton.ClickAsync();
        await page.WaitForURLAsync(url => url.EndsWith("/scrum") || url.EndsWith("/scrum/"), new() { Timeout = 8000 });
    }
}
