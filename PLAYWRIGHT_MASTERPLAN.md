# Playwright E2E Masterplan

This is the living reference for E2E test coverage. Update it whenever you add a route, feature, or test file. It doubles as the run guide for local development, CI, and pre-publish verification.

---

## Tech stack

- **Language:** C# 12 / .NET 8
- **Framework:** xUnit 2.9.2 + Microsoft.Playwright 1.47.0 (Chromium)
- **Assertions:** Playwright `Assertions.Expect(...)` + FluentAssertions `.Should()`
- **Config:** Environment variables (no `playwright.config.json`)
- **Auto-skip:** Tests use `[E2EFact]` — silently skipped unless `RunE2E=true`

---

## Running locally

### One-time prerequisites

```bash
# Install Playwright browsers (Chromium only)
cd tests/Catalog.E2ETests
dotnet build -c Release
pwsh bin/Release/net8.0/playwright.ps1 install --with-deps chromium
```

### Normal run

```bash
# bash / WSL / macOS
./scripts/test-e2e.sh

# PowerShell / Windows
.\scripts\test-e2e.ps1
```

The script starts both apps, waits for `/health`, runs the tests, then tears down.

### Watch the browser

```bash
HEADED=1 ./scripts/test-e2e.sh
```

### Run a single test class

```bash
RunE2E=true dotnet test tests/Catalog.E2ETests --filter "FullyQualifiedName~BoardgameTests"
```

### Run a single test method

```bash
RunE2E=true dotnet test tests/Catalog.E2ETests --filter "FullyQualifiedName~BoardgameTests.Search_narrows_results"
```

---

## Running in CI

The `.github/workflows/ci.yml` file contains an `e2e-tests` job that:

1. Builds the solution in Release mode
2. Installs Playwright Chromium
3. Starts `Catalog.Api` and `Catalog.Web` in the background
4. Waits up to 90 s for both `/health` endpoints to respond
5. Runs `dotnet test tests/Catalog.E2ETests` with `RunE2E=true`
6. Uploads TRX results and API/Web logs as artifacts

The `publish` job has `needs: [build-test, security-scan, e2e-tests]` — E2E failures block artifact creation and deployment.

---

## Environment variables

| Variable | Default | Purpose |
|---|---|---|
| `RunE2E` | *(not set)* | Set to `true` to enable tests |
| `HEADED` | `0` | Set to `1` to show browser (200ms slowMo) |
| `CATALOG_API_URL` | `https://localhost:5443` | API base URL |
| `CATALOG_WEB_URL` | `https://localhost:5444` | Web / Blazor base URL |
| `CATALOG_API_LOG` | `test-e2e-api.log` | Log file DevEmail reads for 2FA codes |
| `CATALOG_TEST_USER_EMAIL` | `user@catalog.local` | User-role test account email |
| `CATALOG_TEST_USER_PASSWORD` | `User#12345` | User-role test account password |
| `CATALOG_TEST_READER_EMAIL` | `reader@catalog.local` | Reader-role test account email |
| `CATALOG_TEST_READER_PASSWORD` | `Reader#12345` | Reader-role test account password |

---

## Page Object Models

| Class | File | Key selectors |
|---|---|---|
| `LoginPage` | `Pages/LoginPage.cs` | `GetByPlaceholder("admin@catalog.local")`, `GetByPlaceholder("000000")`, `.error` |
| `HomePage` | `Pages/HomePage.cs` | `.feature-card` |
| `CatalogListPage` | `Pages/CatalogListPage.cs` | `.filters`, `.card-grid`, `.item-card`, `.search-input`, `.results-count`, `.filters-clear` |
| `CatalogDetailPage` | `Pages/CatalogDetailPage.cs` | `.detail-hero`, `.back-link`, `.detail-hero h1`, `.fact` |
| `ScrumRepositoriesPage` | `Pages/ScrumRepositoriesPage.cs` | `.scrum-card`, `.inline-form`, `.results-count` |
| `ScrumRepositoryDetailPage` | `Pages/ScrumRepositoryDetailPage.cs` | `[role=tab]`, `.scrum-card`, `.tree-node` |
| `ScrumBacklogPage` | `Pages/ScrumBacklogPage.cs` | `.data-table tbody tr`, `.modal`, `.filters select` |
| `ScrumBoardPage` | `Pages/ScrumBoardPage.cs` | `.kanban`, `.kanban-col`, `.kanban-card`, `.wip`, `.wip.over`, `.move-select` |

---

## Test file directory

| File | Class | Tests | Auth |
|---|---|---|---|
| `LoginFlowTests.cs` | `LoginFlowTests` | 3 | none / admin |
| `HomeAndCatalogsTests.cs` | `HomeAndCatalogsTests` | 5 | none |
| `PersistentSessionTests.cs` | `PersistentSessionTests` | 2 | admin |
| `AuthTests.cs` | `AuthTests` | 8 | admin / none |
| `BoardgameTests.cs` | `BoardgameTests` | 11 | none + admin |
| `MovieTests.cs` | `MovieTests` | 11 | none |
| `BookTests.cs` | `BookTests` | 8 | none |
| `ComputerGameTests.cs` | `ComputerGameTests` | 9 | none |
| `ScrumRepositoryTests.cs` | `ScrumRepositoryTests` | 10 | admin |
| `ScrumBacklogTests.cs` | `ScrumBacklogTests` | 10 | admin |
| `ScrumBoardTests.cs` | `ScrumBoardTests` | 10 | admin |
| `ScrumWorkItemTests.cs` | `ScrumWorkItemTests` | 13 | admin |
| `ScrumSprintTests.cs` | `ScrumSprintTests` | 5 | admin |
| `NavigationTests.cs` | `NavigationTests` | 7 | none + admin |
| `ErrorHandlingTests.cs` | `ErrorHandlingTests` | 8 | none + admin |
| **Total** | | **~120** | |

---

## CSS selector inventory

| Selector | Used in | Blazor component (expected) |
|---|---|---|
| `.feature-card` | HomePage, HomeAndCatalogsTests | `Home.razor` |
| `.filters` | CatalogListPage | Catalog list pages |
| `.card-grid` | CatalogListPage | Catalog list pages |
| `.item-card` | CatalogListPage | Catalog list pages |
| `.search-input` | CatalogListPage, ScrumRepositoriesPage | Filter sidebars |
| `.results-count` | CatalogListPage, ScrumRepositoriesPage | Catalog + Scrum lists |
| `.filters-clear` | CatalogListPage | Filter sidebar reset button |
| `.detail-hero` | CatalogDetailPage | Boardgame/Movie/Book/Game detail pages |
| `.back-link` | CatalogDetailPage, ScrumBacklogPage, ScrumBoardPage | Detail + Scrum pages |
| `.fact` | CatalogDetailPage | Detail pages (facts/metadata) |
| `.error` | LoginPage, ErrorHandlingTests | Error banner component |
| `.scrum-card` | ScrumRepositoriesPage, ScrumRepositoryDetailPage | Scrum list items |
| `.inline-form` | ScrumRepositoriesPage, ScrumRepositoryDetailPage | Inline create forms |
| `.data-table` | ScrumBacklogPage | Backlog work item table |
| `.modal` | ScrumBacklogPage, ScrumBoardPage | Work item edit dialog |
| `.kanban` | ScrumBoardPage | Kanban board container |
| `.kanban-col` | ScrumBoardPage | Kanban columns |
| `.kanban-card` | ScrumBoardPage | Cards within kanban columns |
| `.wip` | ScrumBoardPage | WIP limit indicator |
| `.wip.over` | ScrumBoardPage | WIP limit violation indicator |
| `.move-select` | ScrumBoardPage | Move card dropdown |
| `.column-editor-row` | ScrumBoardPage | Column editor rows |
| `.timeline-today-marker` | ScrumSprintTests | Timeline today marker |
| `.badge` | ScrumWorkItemTests | Type/priority badges |
| `.skeleton-grid` | MovieTests, ErrorHandlingTests | Loading skeleton |
| `.tree-node` | ScrumWorkItemTests | Work item tree node |

---

## Known TODOs

- **Boardgame CRUD UI** — `BoardgameTests.Admin_can_create_boardgame` and `Admin_can_delete_boardgame` use guessed selectors. Verify against `src/Catalog.Web/Pages/Boardgames.razor` and update locators.
- **User/Reader seed accounts** — `AuthHelper.SignInAsUserAsync` and `SignInAsReaderAsync` require accounts at `user@catalog.local` and `reader@catalog.local`. Either extend `DataSeeder` in `Catalog.Infrastructure` to create them, or register them via `POST /api/v1/auth/register` before the test run. Until then, `BoardgameTests.Reader_cannot_see_create_edit_buttons` will fail.
- **Registration UI** — no Blazor register page was found. If one exists, add a `Register_new_user_flow` test to `AuthTests`.
- **Scrum tab role** — `ScrumRepositoryDetailPage` uses `GetByRole(AriaRole.Tab, ...)`. Verify the Blazor tab component renders `role="tab"` on the button elements.
- **Scrum filter select order** — `CatalogListPage.SortSelect` and `GenreSelect` use positional nth selectors within `.filters select`. Verify order against the actual Blazor filter component.
- **Timeline CSS classes** — `ScrumSprintTests` uses `.timeline-today-marker`, `.timeline-sprint`, `.sprint-row`. Verify against the Timeline Blazor component.
- **Dialog confirm** — All delete tests use `page.Dialog += (_, d) => d.AcceptAsync()`. If the Blazor app uses a custom confirm modal instead of `window.confirm()`, replace with modal-specific selectors.
- **Parallel test execution** — Multiple test classes that call `AuthHelper.SignInAsAdminAsync` will each trigger a 2FA code. Since `DevEmail.WaitForTwoFactorCodeAsync` reads the LAST code in the log, parallel execution across classes may cause race conditions. Consider adding `[assembly: CollectionBehavior(DisableTestParallelization = true)]` to `E2ETestBase.cs` if flakiness occurs.

---

## How to add a new test

1. Create a test class in `tests/Catalog.E2ETests/` extending `E2ETestBase`.
2. Use `[E2EFact]` (not `[Fact]`) on every test method.
3. Start each test with `var (ctx, page) = await Fixture.NewPageAsync(); await using var _ = ctx;`.
4. Call `await AuthHelper.SignInAsAdminAsync(page)` if the feature requires auth.
5. Use an existing POM from `Pages/` or add a new POM if the page is new.
6. Update the **Test file directory** table above.
7. Update the **CSS selector inventory** if new selectors were introduced.

---

## Troubleshooting

| Symptom | Cause | Fix |
|---|---|---|
| All tests skipped | `RunE2E` env var not set | Use `./scripts/test-e2e.sh` or set `RunE2E=true` |
| `Browser not initialised` | Playwright browsers not installed | Run `pwsh bin/Release/net8.0/playwright.ps1 install --with-deps chromium` |
| `No 2FA code found` timeout | API log file not captured | Check `CATALOG_API_LOG` path; ensure API is writing to `test-e2e-api.log` |
| HTTPS cert errors | Dev certificate not trusted | `BrowserFixture` already sets `IgnoreHTTPSErrors = true` — no action needed |
| Tests fail after schema change | Database schema mismatch | Delete `src/Catalog.Api/catalog.db` and restart |
| Selector not found | CSS class changed in Blazor component | Check the relevant `.razor` file and update the POM locator |

See also: `TROUBLESHOOTING.md` for app-level issues.
