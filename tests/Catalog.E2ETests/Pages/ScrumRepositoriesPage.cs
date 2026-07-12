using Microsoft.Playwright;

namespace Catalog.E2ETests.Pages;

internal sealed class ScrumRepositoriesPage(IPage page)
{
    public ILocator SearchInput => page.Locator(".search-input").First;
    public ILocator SortSelect => page.Locator(".filters select").First;
    public ILocator AllUsersCheckbox => page.Locator("input[type='checkbox']").First;
    public ILocator NewRepositoryButton => page.GetByRole(AriaRole.Button, new() { Name = "New Repository" });
    public ILocator RepositoryCards => page.Locator(".scrum-card");
    public ILocator ResultsCount => page.Locator(".results-count");
    public ILocator CreateNameInput => page.Locator(".inline-form input[placeholder*='name'], .inline-form input").Nth(0);
    public ILocator CreateKeyInput => page.Locator(".inline-form input[placeholder*='key'], .inline-form input").Nth(1);
    public ILocator CreateDescriptionInput => page.Locator(".inline-form textarea, .inline-form input").Last;
    public ILocator CreateButton => page.Locator(".inline-form").GetByRole(AriaRole.Button, new() { Name = "Create" });

    public async Task GoToAsync()
    {
        await page.GotoAsync("/scrum");
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    public async Task CreateRepositoryAsync(string name, string key, string? description = null)
    {
        await NewRepositoryButton.ClickAsync();
        await CreateNameInput.FillAsync(name);
        await CreateKeyInput.FillAsync(key);
        if (description is not null)
            await CreateDescriptionInput.FillAsync(description);
        await CreateButton.ClickAsync();
        await page.WaitForURLAsync(url => url.Contains("/scrum/") && !url.EndsWith("/scrum"), new() { Timeout = 8000 });
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }
}
