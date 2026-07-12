# Wiring up your new `CatalogVerticalName` vertical

The template stamped out 7 files. Four other files need a one-line edit each to wire everything together. Open each one, paste the change, save.

## 1. `src/Catalog.Infrastructure/Persistence/CatalogDbContext.cs`

Add the DbSet:

```csharp
public DbSet<CatalogVerticalName> CatalogVerticalPlural => Set<CatalogVerticalName>();
```

(Add a `using Catalog.Domain.CatalogVerticalNames;` at the top if not present.)

## 2. `src/Catalog.Application/Common/IReadOnlyDbContext.cs`

Add the IQueryable:

```csharp
IQueryable<CatalogVerticalName> CatalogVerticalPlural { get; }
```

(Add the `using` at the top.)

## 3. `src/Catalog.Api/Program.cs`

Add the endpoint registration alongside the others (look for `app.MapBoardgames();`):

```csharp
app.MapCatalogVerticalPlural();
```

## 4. `src/Catalog.Web/Components/Layout/MainLayout.razor`

Add the nav link:

```html
<NavLink href="/catalog-vertical-route">CatalogVerticalPlural</NavLink>
```

## 5. `src/Catalog.Web/Components/_Imports.razor` (optional)

If you want to use the DTO without fully-qualifying it:

```csharp
@using Catalog.Shared.Contracts.CatalogVerticalNames
```

---

## Then…

```bash
# Delete the old DB so the new table is created
rm src/Catalog.Api/catalog.db

# Build and run
dotnet build
dotnet run --project src/Catalog.Api &
dotnet run --project src/Catalog.Web
```

Visit `/catalog-vertical-route` — empty grid, no errors. Add data through the API (or write a seeder for it in `DatabaseSeeder.cs`).

## What you got vs. what you don't

**Included:** Domain entity (with image/rating/external-id pattern), EF config (with indexes), DTO, paged + filtered + sorted read-side queries, genre facets endpoint, listing + detail Blazor pages with filters, search, pagination, skeleton loaders, and rating badges. Everything visual, every shape consistent with Boardgames/Movies/Books/Computer Games.

**Not included** (add when you need them):
- **Write-side commands** (Create/Update/Delete). The other catalogs only have Boardgames doing full CRUD; the template follows the read-only pattern of Movies/Books/ComputerGames.
- **External importer** (BGG/TMDb/RAWG analog). If your topic has a free public API, copy one of the existing importers in `src/Catalog.Infrastructure/Imports/` as a starting point.
- **Unit/integration tests**. Mirror the pattern from `tests/Catalog.UnitTests/Integration/MovieQueriesTests.cs` — it's about 50 lines.
