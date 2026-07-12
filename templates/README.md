# Catalog Vertical Template

A `dotnet new` template that scaffolds a complete read-side catalog vertical — Domain entity, EF config, DTOs, queries, API endpoints, and Blazor pages — all in one command.

## Install (one-time)

From the repo root:

```bash
dotnet new install ./templates/catalog-vertical
```

You should see:

```
Templates                                  Short Name          Language  Tags
-----------------------------------------  ------------------  --------  -----------------
Catalog Vertical Slice                     catalog-vertical    [C#]      Catalog/Vertical
```

## Use

```bash
# From the repo root
dotnet new catalog-vertical -n Song --PluralName Songs --RouteSegment songs
```

The `-n` flag is the singular form (used for the entity, DTO, etc.).
`--PluralName` is the plural form for DbSet, route group, and Blazor page title.
`--RouteSegment` is the URL slug (kebab-case for things like "tv-shows").

If you skip the optional parameters, they default to lowercase-pluralized name. Be explicit when the topic is irregular (e.g. `Person` → plural `People`, route `people`).

### Examples

```bash
# A "Songs" catalog at /songs
dotnet new catalog-vertical -n Song --PluralName Songs --RouteSegment songs

# A "TV Shows" catalog at /tv-shows
dotnet new catalog-vertical -n TvShow --PluralName TvShows --RouteSegment tv-shows

# Already-pluralized "Anime" at /anime
dotnet new catalog-vertical -n AnimeSeries --PluralName Anime --RouteSegment anime
```

## After scaffolding

The template generates 7 files into the right places under `src/`. It also writes a `WIRING-UP.md` in the project root that lists the 4 other files needing a one-line edit. Total scaffold-to-running time: ~3 minutes.

## Uninstall

```bash
dotnet new uninstall ./templates/catalog-vertical
```

## Why a template instead of a script?

`dotnet new` is the standard mechanism in .NET — same one Microsoft uses for `dotnet new webapp`. Works on every platform without bash/PowerShell differences. IDE integrations (VS, Rider) can also surface the template in their "new project" dialogs once installed.
