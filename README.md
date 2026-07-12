# Catalog Platform

A modular .NET 8 catalog platform exposing a public REST API and a Blazor front-end. Built around **CQRS**, **Domain-Driven Design**, JWT auth with `Admin / User / Reader` roles, and **Entity Framework Core 8** with SQLite (swappable to PostgreSQL or SQL Server).

Bounded contexts: **Boardgames**, **Movies**, **Books**, **Computer Games** (the four main catalogs, with image-rich data from public APIs), plus **Recipes**, **Music Albums**, **TV Shows**, **Anime**, and **Restaurants**.

> See [`architecture.md`](./architecture.md) for the full design document.

> **Upgrading from a previous version?** The schema added new columns (image, rating, external IDs). Delete `src/Catalog.Api/catalog.db` before the first run, or run `./migrate.sh add AddImageAndRating && ./migrate.sh update`.

---

## Prerequisites

- **.NET 8 SDK** — https://dotnet.microsoft.com/download/dotnet/8.0
- **Visual Studio 2022 17.10+** (Windows / Mac) or **Rider** or **VS Code with C# Dev Kit**
- (Optional) **dotnet-ef** for migration commands:
  ```bash
  dotnet tool install --global dotnet-ef --version 8.*
  ```

The default development database is **SQLite** — no installation needed; a `catalog.db` file is created next to `Catalog.Api`.

---

## Quick start

### Open in Visual Studio

1. Open `CatalogPlatform.sln`.
2. Right-click the solution → **Set Startup Projects…** → *Multiple startup projects* → set both `Catalog.Api` and `Catalog.Web` to **Start**.
3. Press **F5**.

The API opens Swagger at `https://localhost:5443/swagger` and the Blazor UI runs at `https://localhost:5444`.

### Or from the command line

```bash
# Restore + build everything
dotnet build

# Run the API (in one terminal)
dotnet run --project src/Catalog.Api

# Run the Blazor web (in another terminal)
dotnet run --project src/Catalog.Web

# Run unit tests
dotnet test
```

---

## Database & migrations

The API auto-bootstraps the database on startup:

- **No migrations present** → calls `EnsureCreatedAsync()` to build the schema directly from the model.
- **Migrations present** → calls `MigrateAsync()` to apply pending migrations.

Either way, reference data is seeded (a few items per catalog) and a default admin account is created:

| Email | Password | Role | 2FA |
|---|---|---|---|
| `admin@catalog.local` | `Admin#12345` | `Admin` | **on by default** |

> **Change this password before going anywhere near production.**

> **Important.** Once you generate your first migration with `./migrate.sh add Initial`, **delete the existing `catalog.db` file** before next run. Databases created by `EnsureCreated` don't have an `__EFMigrationsHistory` table, so `MigrateAsync` would try to re-create everything and fail.

### Logging in (with 2FA)

The seeded admin has 2FA enabled. To log in:

1. Enter `admin@catalog.local` / `Admin#12345`. The API issues a **challenge ID** instead of tokens.
2. The 6-digit verification code is "sent" via the configured email provider.
3. **In dev**, the email provider defaults to `"Log"` — it just writes the email to the API console window. Look for a block beginning with `──── EMAIL (dev) ────` and copy the 6-digit code into the Blazor 2FA prompt.
4. Switch to real SMTP by setting `Email:Provider` to `"Smtp"` in `appsettings.json` and filling in the SMTP host / username / password.

To turn 2FA off for an account, call `POST /api/v1/auth/2fa` with `{ "enabled": false }` while authenticated.

---

## Deployment

**Fastest path — one command, guided**:

```bash
./scripts/go-live.sh            # macOS / Linux / WSL
.\scripts\go-live.ps1           # Windows
```

This walks through every stage from prerequisite checks → Azure sign-in → provisioning → publishing → DNS records → HTTPS, pausing only for the two manual steps (Cloudflare purchase, pasting DNS records). About 30 minutes end-to-end.

Safe to interrupt and resume:
```bash
./scripts/go-live.sh --resume
```

Or skip the custom domain and just use `*.azurewebsites.net`:
```bash
./scripts/go-live.sh --skip-domain
```

**Step-by-step reference**: see [`GOING-LIVE.md`](./GOING-LIVE.md) for what each stage does + a troubleshooting section. The script automates that document.

**Other deploy targets** (Linux VPS, raw artifacts, GHCR images): see [`DEPLOY.md`](./DEPLOY.md).

---

## Real catalog data — free public APIs

After seeding the local fallback data, the API runs a set of importers that pull rich data from public APIs. Each importer is silently skipped if its API key isn't configured — you can opt in to whichever ones you want.

| Catalog | Source | Free key needed? | Sign-up |
|---|---|---|---|
| **Boardgames** | BoardGameGeek XML API 2 | ❌ no key | works out of the box |
| **Books** | Open Library | ❌ no key | works out of the box |
| **Movies** | TMDb (The Movie Database) | ✅ free, instant | <https://www.themoviedb.org/settings/api> |
| **Computer Games** | RAWG | ✅ free, instant | <https://rawg.io/apidocs> |

### Adding the API keys

Open `src/Catalog.Api/appsettings.json` and fill in:

```jsonc
"Imports": {
  "RunOnStartup": true,
  "MaxItemsPerSource": 24,
  "Tmdb": { "ApiKey": "your-tmdb-key-here" },
  "Rawg": { "ApiKey": "your-rawg-key-here" }
}
```

The Boardgames and Books importers run with no setup. After the first successful run, the importer marks each item with an `ExternalSource` (e.g. `BGG`, `TMDb`) and won't re-import on subsequent startups.

To force a fresh import: stop the app, delete `catalog.db`, and start again.

> **Don't commit your real keys.** For dev, use `dotnet user-secrets` instead:
> ```bash
> cd src/Catalog.Api
> dotnet user-secrets set "Imports:Tmdb:ApiKey" "your-key"
> dotnet user-secrets set "Imports:Rawg:ApiKey" "your-key"
> ```

### Migration commands

The convenience scripts live in the repo root.

#### Linux / macOS

```bash
./migrate.sh add InitialCreate         # create a new migration
./migrate.sh update                    # apply migrations to the DB
./migrate.sh remove                    # drop the most recent un-applied migration
./migrate.sh script                    # generate an idempotent SQL script
```

#### Windows (PowerShell)

```powershell
.\migrate.ps1 add InitialCreate
.\migrate.ps1 update
.\migrate.ps1 remove
.\migrate.ps1 script
```

#### Or use the EF CLI directly

```bash
dotnet ef migrations add InitialCreate -p src/Catalog.Infrastructure -s src/Catalog.Api
dotnet ef database   update             -p src/Catalog.Infrastructure -s src/Catalog.Api
dotnet ef migrations remove             -p src/Catalog.Infrastructure -s src/Catalog.Api
dotnet ef migrations script -p src/Catalog.Infrastructure -s src/Catalog.Api -o migrate.sql --idempotent
```

#### Or from Visual Studio

**Tools → NuGet Package Manager → Package Manager Console**, set the default project to `Catalog.Infrastructure`:

```powershell
Add-Migration InitialCreate -StartupProject Catalog.Api
Update-Database              -StartupProject Catalog.Api
```

### Switching to PostgreSQL or SQL Server

1. Replace the EF provider package in `src/Catalog.Infrastructure/Catalog.Infrastructure.csproj`:
   - `Microsoft.EntityFrameworkCore.Sqlite` → `Npgsql.EntityFrameworkCore.PostgreSQL` (or `Microsoft.EntityFrameworkCore.SqlServer`).
2. Change `opt.UseSqlite(...)` to `opt.UseNpgsql(...)` (or `opt.UseSqlServer(...)`) in `Catalog.Infrastructure/DependencyInjection.cs`.
3. Update `ConnectionStrings:Default` in `appsettings.json`.
4. Delete the `Migrations/` folder and run `./migrate.sh add Initial` again — migrations are provider-specific.

---

## Architecture overview

```
src/
├── Catalog.Domain/          aggregates, value objects, domain events
├── Catalog.Application/     CQRS handlers (MediatR), validators, ports
├── Catalog.Infrastructure/  EF Core, repositories, Identity, JWT, AuthService
├── Catalog.Shared/          DTOs shared between API & UI
├── Catalog.Helpers/         static utility helpers + DI server services
├── Catalog.Api/             ASP.NET Core Minimal API, endpoints, middleware
└── Catalog.Web/             Blazor Server UI

tests/
└── Catalog.UnitTests/       domain + application tests (xUnit, FluentAssertions)
```

Dependencies always flow inward: `Web → API → Application → Domain ← Infrastructure`.

---

## API tour

Swagger lives at `https://localhost:5443/swagger`. Quick Curl tour once the API is running:

```bash
# 1. Public read — no auth needed
curl https://localhost:5443/api/v1/boardgames -k

# 2. Login as the seeded admin
curl -X POST https://localhost:5443/api/v1/auth/login -k \
  -H "Content-Type: application/json" \
  -d '{"email":"admin@catalog.local","password":"Admin#12345"}'

# 3. Use the access token from the response above
TOKEN="...paste accessToken here..."

# 4. Create a boardgame (User or Admin role required)
curl -X POST https://localhost:5443/api/v1/boardgames -k \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "title":"Terraforming Mars","description":"Make Mars habitable.",
    "minPlayers":1,"maxPlayers":5,"playTimeMinutes":120,
    "price":70,"currency":"EUR","designer":"Jacob Fryxelius","publisher":"FryxGames"
  }'
```

### Roles

- **Reader** — read public + reader-only endpoints.
- **User** — Reader rights + create/update.
- **Admin** — everything; the only role allowed to delete.

The first registered user automatically becomes `Admin`; everyone else becomes `User`. Use the seeded admin to add other users via the API.

---

## Running tests

The solution has three test projects:

| Project | What it tests | How long |
|---|---|---|
| `Catalog.UnitTests` | Domain rules, validators, handlers (mocked repos), and **integration** tests against an in-memory SQLite with the real EF + MediatR pipeline. | <2s |
| `Catalog.IntegrationTests` | API contract tests via `WebApplicationFactory<Program>` — real HTTP through the full middleware stack, captures 2FA emails, verifies the auth flow end-to-end. | ~3s |
| `Catalog.E2ETests` | Playwright (C#) running real Chromium against the running dev server. Smoke tests on home + each catalog grid, login flow, 2FA prompt. | ~15s |

### All tests except E2E

```bash
dotnet test
```

E2E tests are decorated with `[E2EFact]` which auto-skips when `RunE2E=true` isn't set — so `dotnet test` runs fast on the whole solution by default.

### E2E tests

Use the helper script. It boots both apps, waits for them to be healthy, runs the Playwright tests, and tears down:

```bash
./scripts/test-e2e.sh                 # macOS / Linux
.\scripts\test-e2e.ps1                # Windows
HEADED=1 ./scripts/test-e2e.sh        # watch the browser work
```

First-run only — install the Playwright browsers (Chromium):

```bash
cd tests/Catalog.E2ETests
dotnet build
pwsh bin/Debug/net8.0/playwright.ps1 install
```

### Code coverage

```bash
dotnet test --collect:"XPlat Code Coverage"
```

---

## Project layout in Visual Studio

The solution uses two solution folders, `src` and `tests`. The Boardgames vertical (Domain → Application → Infrastructure → API → Web) is the **reference implementation** — every other catalog (Movies, Books, …) follows the same pattern. Their domain entities exist; their full CQRS slices are left as the next implementation step.

---

## License

For demonstration purposes. Use freely; ship at your own risk.
