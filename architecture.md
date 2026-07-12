# Web Architecture — CQRS + Domain-Driven Design

A modular .NET solution exposing a public REST API and a Blazor front‑end, built around **CQRS**, **DDD**, JWT‑based authentication, and a role system (`Admin`, `User`, `Reader`). The platform hosts multiple bounded contexts: Boardgames, Computer Games, Movies, Books, Recipes, Music Albums, TV Shows, Anime, and Restaurants.

---

## 1. Goals

- Clear separation between **read** and **write** sides (CQRS).
- Each catalog (Boardgames, Movies, …) is its own **bounded context** following DDD.
- Public REST API with `GET`-many, `GET`-by-id, `POST`, `PUT`, `DELETE`.
- Blazor UI (Server + WebAssembly) reusing **static** and **server-side helpers**.
- Strong auth: ASP.NET Identity + JWT, with `Admin`, `User`, `Reader` roles.
- Reproducible CI/CD pipeline (build, test, scan, deploy).

---

## 2. High-level Architecture

```
┌──────────────────────┐      ┌──────────────────────┐
│   Blazor (Server +   │ ───► │    Public REST API   │
│   WebAssembly)       │      │   (ASP.NET Core)     │
└──────────────────────┘      └──────────┬───────────┘
                                         │
                          ┌──────────────┴──────────────┐
                          │       Application Layer     │
                          │  (Commands, Queries, DTOs)  │
                          └──────────────┬──────────────┘
                                         │
                          ┌──────────────┴──────────────┐
                          │         Domain Layer        │
                          │ (Entities, Value Objects,   │
                          │  Aggregates, Domain Events) │
                          └──────────────┬──────────────┘
                                         │
                          ┌──────────────┴──────────────┐
                          │     Infrastructure Layer    │
                          │  (EF Core, Identity, Auth,  │
                          │   Caching, Messaging)       │
                          └─────────────────────────────┘
```

### Layers (Onion / Clean Architecture)

| Layer | Responsibility | Depends on |
|---|---|---|
| **Domain** | Aggregates, entities, value objects, domain events, business invariants. | — |
| **Application** | Use cases, CQRS handlers, validators, DTOs, ports (interfaces). | Domain |
| **Infrastructure** | EF Core, repositories, identity provider, JWT, caching, email. | Application, Domain |
| **API** | HTTP endpoints, versioning, OpenAPI, auth middleware. | Application |
| **Web (Blazor)** | UI components, helpers, state, calls to API. | Application contracts |

---

## 3. Solution Structure

```
src/
├── Catalog.Domain/                # entities, value objects, events
├── Catalog.Application/           # commands, queries, validators
├── Catalog.Infrastructure/        # EF Core, identity, JWT, caching
├── Catalog.Api/                   # public REST API
├── Catalog.Web/                   # Blazor Server host
├── Catalog.Web.Client/            # Blazor WASM client
├── Catalog.Shared/                # DTO contracts shared with clients
└── Catalog.Helpers/               # static + server helpers
tests/
├── Catalog.UnitTests/
├── Catalog.IntegrationTests/
└── Catalog.ApiTests/
```

---

## 4. CQRS

**Commands** mutate state and return only acknowledgements/IDs.
**Queries** are read-only and return DTOs straight from a read model (or projection).

### Command example

```csharp
public sealed record CreateBoardgameCommand(
    string Title,
    int MinPlayers,
    int MaxPlayers,
    int PlayTimeMinutes,
    decimal Price) : IRequest<Guid>;

public sealed class CreateBoardgameHandler
    : IRequestHandler<CreateBoardgameCommand, Guid>
{
    private readonly IBoardgameRepository _repo;
    private readonly IUnitOfWork _uow;

    public CreateBoardgameHandler(IBoardgameRepository repo, IUnitOfWork uow)
        => (_repo, _uow) = (repo, uow);

    public async Task<Guid> Handle(CreateBoardgameCommand cmd, CancellationToken ct)
    {
        var bg = Boardgame.Create(
            cmd.Title,
            new PlayerRange(cmd.MinPlayers, cmd.MaxPlayers),
            TimeSpan.FromMinutes(cmd.PlayTimeMinutes),
            Money.Eur(cmd.Price));

        await _repo.AddAsync(bg, ct);
        await _uow.SaveChangesAsync(ct);
        return bg.Id;
    }
}
```

### Query example

```csharp
public sealed record GetBoardgamesQuery(
    int Page = 1,
    int PageSize = 20,
    string? Search = null) : IRequest<PagedResult<BoardgameDto>>;

public sealed class GetBoardgamesHandler
    : IRequestHandler<GetBoardgamesQuery, PagedResult<BoardgameDto>>
{
    private readonly IReadOnlyDbContext _db;
    public GetBoardgamesHandler(IReadOnlyDbContext db) => _db = db;

    public async Task<PagedResult<BoardgameDto>> Handle(
        GetBoardgamesQuery q, CancellationToken ct)
    {
        var query = _db.Boardgames.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(q.Search))
            query = query.Where(x => x.Title.Contains(q.Search));

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderBy(x => x.Title)
            .Skip((q.Page - 1) * q.PageSize)
            .Take(q.PageSize)
            .Select(x => new BoardgameDto(x.Id, x.Title, x.MinPlayers, x.MaxPlayers, x.Price))
            .ToListAsync(ct);

        return new PagedResult<BoardgameDto>(items, total, q.Page, q.PageSize);
    }
}
```

A **MediatR** pipeline handles cross-cutting concerns: `ValidationBehavior`, `LoggingBehavior`, `CachingBehavior`, `TransactionBehavior`.

---

## 5. Domain-Driven Design

### Bounded contexts

Each catalog is its own context with its own aggregate root, repository, schema, and module:

- **Boardgames** — `Boardgame`, `Designer`, `Publisher`
- **ComputerGames** — `Game`, `Studio`, `Platform`
- **Movies** — `Movie`, `Director`, `Genre`
- **Books** — `Book`, `Author`, `Edition`
- **Recipes** — `Recipe`, `Ingredient`, `NutritionFacts`
- **MusicAlbums** — `Album`, `Artist`, `Track`
- **TvShows** — `Show`, `Season`, `Episode`
- **Anime** — `AnimeSeries`, `Studio`, `Episode`
- **Restaurants** — `Restaurant`, `Cuisine`, `Review`

### Aggregate sample

```csharp
public sealed class Boardgame : AggregateRoot
{
    public Guid Id { get; private set; }
    public string Title { get; private set; } = default!;
    public PlayerRange Players { get; private set; } = default!;
    public TimeSpan PlayTime { get; private set; }
    public Money Price { get; private set; } = default!;

    private Boardgame() { } // EF

    public static Boardgame Create(string title, PlayerRange players, TimeSpan playTime, Money price)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Title is required.");
        if (playTime <= TimeSpan.Zero)
            throw new DomainException("Play time must be positive.");

        var bg = new Boardgame
        {
            Id = Guid.NewGuid(),
            Title = title.Trim(),
            Players = players,
            PlayTime = playTime,
            Price = price
        };

        bg.Raise(new BoardgameCreated(bg.Id, bg.Title));
        return bg;
    }

    public void Reprice(Money newPrice)
    {
        if (newPrice.Amount < 0) throw new DomainException("Price cannot be negative.");
        Price = newPrice;
        Raise(new BoardgameRepriced(Id, newPrice.Amount, newPrice.Currency));
    }
}
```

### Value objects

```csharp
public readonly record struct PlayerRange(int Min, int Max)
{
    public PlayerRange : this(Min, Max)
    {
        if (Min < 1 || Max < Min) throw new DomainException("Invalid player range.");
    }
}

public readonly record struct Money(decimal Amount, string Currency)
{
    public static Money Eur(decimal amount) => new(amount, "EUR");
    public static Money Usd(decimal amount) => new(amount, "USD");
}
```

---

## 6. Public REST API

### Conventions

- Versioned: `/api/v1/...`
- JSON only; ISO‑8601 dates; UTF‑8.
- Pagination via `?page=&pageSize=`; filtering via documented query params.
- Errors follow **RFC 7807** (`application/problem+json`).
- All non-`GET` endpoints require auth; `Admin` for destructive actions.

### Endpoint matrix

For every domain (`{domain}` = `boardgames`, `computer-games`, `movies`, `books`, `recipes`, `music-albums`, `tv-shows`, `anime`, `restaurants`):

| Method | Route | Roles | Description |
|---|---|---|---|
| `GET`    | `/api/v1/{domain}`             | Public/Reader | Paged list, filterable. |
| `GET`    | `/api/v1/{domain}/{id}`        | Public/Reader | Single item. |
| `POST`   | `/api/v1/{domain}`             | User, Admin   | Create. |
| `PUT`    | `/api/v1/{domain}/{id}`        | User, Admin   | Update. |
| `PATCH`  | `/api/v1/{domain}/{id}`        | User, Admin   | Partial update. |
| `DELETE` | `/api/v1/{domain}/{id}`        | Admin         | Hard or soft delete. |
| `POST`   | `/api/v1/{domain}/bulk`        | Admin         | Bulk import. |

### Minimal API endpoint example

```csharp
public static class BoardgameEndpoints
{
    public static IEndpointRouteBuilder MapBoardgames(this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/api/v1/boardgames").WithTags("Boardgames");

        g.MapGet("/", async (IMediator m, int page = 1, int pageSize = 20, string? search = null) =>
            Results.Ok(await m.Send(new GetBoardgamesQuery(page, pageSize, search))))
         .AllowAnonymous();

        g.MapGet("/{id:guid}", async (Guid id, IMediator m) =>
            await m.Send(new GetBoardgameByIdQuery(id)) is { } dto
                ? Results.Ok(dto) : Results.NotFound())
         .AllowAnonymous();

        g.MapPost("/", async (CreateBoardgameCommand cmd, IMediator m) =>
        {
            var id = await m.Send(cmd);
            return Results.Created($"/api/v1/boardgames/{id}", new { id });
        }).RequireAuthorization("UserOrAdmin");

        g.MapPut("/{id:guid}", async (Guid id, UpdateBoardgameCommand cmd, IMediator m) =>
        {
            await m.Send(cmd with { Id = id });
            return Results.NoContent();
        }).RequireAuthorization("UserOrAdmin");

        g.MapDelete("/{id:guid}", async (Guid id, IMediator m) =>
        {
            await m.Send(new DeleteBoardgameCommand(id));
            return Results.NoContent();
        }).RequireAuthorization("AdminOnly");

        return app;
    }
}
```

OpenAPI/Swagger is generated at `/swagger`.

---

## 7. Blazor Front-End

A hybrid setup:

- **Blazor Server** for admin areas (low latency, full server access).
- **Blazor WebAssembly** for public catalog browsing (CDN-friendly, offline-capable).
- Shared **Razor Class Library** of components/helpers.

### Static helpers (pure functions, no DI)

`Catalog.Helpers/Static/`:

```csharp
public static class StringHelpers
{
    public static string Slugify(string input) =>
        new string(input.ToLowerInvariant()
            .Replace(' ', '-')
            .Where(c => char.IsLetterOrDigit(c) || c == '-')
            .ToArray());

    public static string Truncate(string s, int max) =>
        string.IsNullOrEmpty(s) || s.Length <= max ? s : s[..max] + "…";
}

public static class FormatHelpers
{
    public static string Money(decimal amount, string currency) =>
        $"{amount:N2} {currency}";

    public static string Duration(TimeSpan t) =>
        t.TotalHours >= 1 ? $"{(int)t.TotalHours}h {t.Minutes}m" : $"{t.Minutes}m";
}

public static class ValidationHelpers
{
    public static bool IsEmail(string s) =>
        !string.IsNullOrWhiteSpace(s) && s.Contains('@') && s.Contains('.');
}
```

### Server-side helpers (DI-driven services)

`Catalog.Helpers/Server/`:

```csharp
public interface ICurrentUserService
{
    Guid? UserId { get; }
    string? UserName { get; }
    IReadOnlyCollection<string> Roles { get; }
    bool IsInRole(string role);
}

public sealed class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _http;
    public CurrentUserService(IHttpContextAccessor http) => _http = http;

    public Guid? UserId =>
        Guid.TryParse(_http.HttpContext?.User.FindFirst("sub")?.Value, out var id) ? id : null;
    public string? UserName => _http.HttpContext?.User.Identity?.Name;
    public IReadOnlyCollection<string> Roles =>
        _http.HttpContext?.User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToArray()
        ?? Array.Empty<string>();
    public bool IsInRole(string role) => Roles.Contains(role);
}

public interface IApiClient
{
    Task<T?> GetAsync<T>(string path, CancellationToken ct = default);
    Task<TResp?> PostAsync<TReq, TResp>(string path, TReq body, CancellationToken ct = default);
    Task PutAsync<TReq>(string path, TReq body, CancellationToken ct = default);
    Task DeleteAsync(string path, CancellationToken ct = default);
}
```

### Reusable components

- `<PagedTable TItem>` — generic data table with sorting + paging.
- `<RoleGuard Role="Admin">…</RoleGuard>` — conditionally renders.
- `<LoadingPanel IsLoading="…">…</LoadingPanel>`
- `<Toast />` + `IToastService` — feedback.

```razor
@typeparam TItem
@inject IApiClient Api

<table class="table">
    <thead>
        <tr>@HeaderTemplate</tr>
    </thead>
    <tbody>
        @foreach (var item in _items)
        {
            <tr>@RowTemplate(item)</tr>
        }
    </tbody>
</table>

@code {
    [Parameter] public string Endpoint { get; set; } = default!;
    [Parameter] public RenderFragment HeaderTemplate { get; set; } = default!;
    [Parameter] public RenderFragment<TItem> RowTemplate { get; set; } = default!;

    private List<TItem> _items = new();

    protected override async Task OnInitializedAsync()
    {
        var page = await Api.GetAsync<PagedResult<TItem>>(Endpoint);
        if (page is not null) _items = page.Items.ToList();
    }
}
```

---

## 8. Authentication & Authorization

### Identity & JWT

- **ASP.NET Core Identity** for user management (passwords, lockout, 2FA).
- **JWT bearer tokens** for API auth + **refresh tokens** stored hashed.
- Optional external providers (Google, Microsoft) via OAuth/OIDC.

### Roles

| Role | Permissions |
|---|---|
| **Reader** | Read public + reader-only endpoints. Cannot write. |
| **User**   | All Reader rights + create/update own resources. |
| **Admin**  | Everything: delete, bulk import, manage users/roles. |

### Login flow

```
Client ──► POST /api/v1/auth/login (email, password)
        ◄── { accessToken, refreshToken, expiresAt }
Client ──► GET /api/v1/movies   Authorization: Bearer <accessToken>
        ◄── 200 OK
Client ──► POST /api/v1/auth/refresh (refreshToken)
        ◄── new pair
```

### JWT issuance

```csharp
public sealed class JwtTokenService : IJwtTokenService
{
    private readonly JwtOptions _opt;
    public JwtTokenService(IOptions<JwtOptions> opt) => _opt = opt.Value;

    public string CreateAccessToken(AppUser user, IEnumerable<string> roles)
    {
        var claims = new List<Claim>
        {
            new("sub", user.Id.ToString()),
            new(ClaimTypes.Name, user.UserName!),
            new(ClaimTypes.Email, user.Email!)
        };
        claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_opt.SigningKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _opt.Issuer,
            audience: _opt.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_opt.AccessMinutes),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
```

### Authorization policies

```csharp
builder.Services.AddAuthorization(o =>
{
    o.AddPolicy("ReaderOrAbove", p => p.RequireRole("Reader", "User", "Admin"));
    o.AddPolicy("UserOrAdmin",   p => p.RequireRole("User", "Admin"));
    o.AddPolicy("AdminOnly",     p => p.RequireRole("Admin"));
});
```

### Security hardening checklist

- HTTPS-only, HSTS, secure cookies, SameSite=Strict for the Blazor Server cookie.
- Password hashing via Identity (PBKDF2) — never roll your own.
- Rate limiting middleware (`AddRateLimiter`) on `/auth/login` and write endpoints.
- Account lockout after N failed attempts.
- CORS allow-list (no wildcards in production).
- CSRF protection for cookie-based flows; antiforgery tokens in Blazor forms.
- OWASP headers (CSP, X-Content-Type-Options, Referrer-Policy, Permissions-Policy).
- Input validation via FluentValidation in the MediatR pipeline.
- Centralized exception handling → RFC 7807 responses; never leak stack traces.
- Secrets in **Azure Key Vault** / **AWS Secrets Manager** / dotnet user-secrets locally.
- Audit log for admin actions (who did what, when, from which IP).

---

## 9. Persistence — EF Core & Migrations

The Infrastructure layer uses **Entity Framework Core 8** as the ORM. The default development database is **SQLite** (zero-install, file-based — perfect for getting started). Switching to **PostgreSQL** or **SQL Server** is a one-line change in `appsettings.json` plus a different EF provider package.

### Why EF Core

- LINQ-first query API — the read side of CQRS becomes a clean, projection-based `IQueryable`.
- Strong typing all the way from `DbSet<T>` to the materialized DTO.
- Migrations are first-class: schema is **code**, versioned in git alongside the domain.
- Provider-agnostic: SQLite for dev, PostgreSQL / SQL Server / MySQL for prod, all with the same code.

### Connection string

```jsonc
// appsettings.json
"ConnectionStrings": {
  "Default": "Data Source=catalog.db"           // SQLite (dev default)
  // "Default": "Host=localhost;Database=catalog;Username=postgres;Password=…"   // PostgreSQL
  // "Default": "Server=.;Database=Catalog;Trusted_Connection=True;TrustServerCertificate=True" // SQL Server
}
```

### Configuring the DbContext

```csharp
// Catalog.Infrastructure/DependencyInjection.cs
services.AddDbContext<CatalogDbContext>(opt =>
    opt.UseSqlite(configuration.GetConnectionString("Default")));
```

`CatalogDbContext` inherits from `IdentityDbContext<AppUser, AppRole, Guid>` so users, roles, and the catalog tables all live in the same context — one connection, one transaction.

### Entity configuration via `IEntityTypeConfiguration<T>`

Each aggregate gets its own `*.Configuration` class so the domain stays free of EF attributes:

```csharp
public sealed class BoardgameConfiguration : IEntityTypeConfiguration<Boardgame>
{
    public void Configure(EntityTypeBuilder<Boardgame> b)
    {
        b.ToTable("Boardgames");
        b.HasKey(x => x.Id);
        b.Property(x => x.Title).IsRequired().HasMaxLength(200);

        // Value objects are mapped as complex (owned) properties.
        b.ComplexProperty(x => x.Players, p =>
        {
            p.Property(r => r.Min).HasColumnName("MinPlayers");
            p.Property(r => r.Max).HasColumnName("MaxPlayers");
        });

        b.ComplexProperty(x => x.Price, p =>
        {
            p.Property(m => m.Amount).HasColumnName("PriceAmount").HasPrecision(18, 2);
            p.Property(m => m.Currency).HasColumnName("PriceCurrency").HasMaxLength(3);
        });

        b.HasIndex(x => x.Title);
        b.Ignore(x => x.DomainEvents);          // never persisted
    }
}
```

All configurations are picked up automatically:

```csharp
modelBuilder.ApplyConfigurationsFromAssembly(typeof(CatalogDbContext).Assembly);
```

### Migrations — the easy way

Migrations live in `Catalog.Infrastructure/Migrations/`. The startup project for migration commands is always `Catalog.Api` (it has the connection string).

#### One-time setup

```bash
dotnet tool install --global dotnet-ef --version 8.*
```

#### Everyday commands

```bash
# from the repo root

# 1. Add a migration after changing the domain or a configuration
dotnet ef migrations add <Name> -p src/Catalog.Infrastructure -s src/Catalog.Api

# 2. Apply pending migrations to the configured database
dotnet ef database update -p src/Catalog.Infrastructure -s src/Catalog.Api

# 3. Roll back to a previous migration (or empty schema)
dotnet ef database update <PreviousMigrationName> -p src/Catalog.Infrastructure -s src/Catalog.Api
dotnet ef database update 0 -p src/Catalog.Infrastructure -s src/Catalog.Api

# 4. Remove the most recent (un-applied) migration
dotnet ef migrations remove -p src/Catalog.Infrastructure -s src/Catalog.Api

# 5. Generate a SQL script (for prod review / DBA approval)
dotnet ef migrations script -p src/Catalog.Infrastructure -s src/Catalog.Api -o migrate.sql --idempotent
```

A `migrate.sh` / `migrate.ps1` script in the repo root wraps these so contributors only have to type `./migrate.sh add Initial`.

#### From inside Visual Studio

Open **Tools → NuGet Package Manager → Package Manager Console**, set the default project to `Catalog.Infrastructure`, and run:

```powershell
Add-Migration Initial -StartupProject Catalog.Api
Update-Database -StartupProject Catalog.Api
```

### Auto-migrate on startup (dev only)

To make the app runnable from a fresh clone, the API applies pending migrations and seeds reference data on startup:

```csharp
// Catalog.Infrastructure/Persistence/DatabaseSeeder.cs
public static async Task SeedAsync(IServiceProvider services)
{
    using var scope = services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<CatalogDbContext>();

    await db.Database.MigrateAsync();           // auto-apply pending migrations
    await SeedRolesAsync(scope.ServiceProvider);
    await SeedAdminAsync(scope.ServiceProvider);
    await SeedCatalogAsync(db, logger);
}

// Program.cs
await DatabaseSeeder.SeedAsync(app.Services);
app.Run();
```

> **Production note.** Auto-migration on startup is convenient for development but risky in production where multiple replicas might race. For prod, generate an **idempotent SQL script** with `dotnet ef migrations script --idempotent` and apply it as a separate, gated step in the CI/CD pipeline (see section 10).

### Switching providers

| Provider | NuGet package | `Use…` call |
|---|---|---|
| SQLite | `Microsoft.EntityFrameworkCore.Sqlite` | `opt.UseSqlite(cs)` |
| PostgreSQL | `Npgsql.EntityFrameworkCore.PostgreSQL` | `opt.UseNpgsql(cs)` |
| SQL Server | `Microsoft.EntityFrameworkCore.SqlServer` | `opt.UseSqlServer(cs)` |
| MySQL | `Pomelo.EntityFrameworkCore.MySql` | `opt.UseMySql(cs, ServerVersion.AutoDetect(cs))` |

Migrations are **provider-specific** — when switching, regenerate them: `dotnet ef migrations remove` then `dotnet ef migrations add Initial` again.

### C# language features used

- `record` and `record struct` for DTOs and value objects.
- `required` properties on identity types.
- Primary constructors for terse handler classes.
- File-scoped namespaces, top-level `using`s, target-typed `new()`.
- Nullable reference types are **enabled solution-wide** — `<Nullable>enable</Nullable>`.
- `ImplicitUsings` keeps the namespace noise down.

---

## 10. CI/CD Pipeline

GitHub Actions example, but the same stages map 1:1 to Azure DevOps or GitLab CI.

```yaml
# .github/workflows/ci-cd.yml
name: CI/CD

on:
  push:
    branches: [main, develop]
  pull_request:
    branches: [main]

env:
  DOTNET_VERSION: '8.0.x'
  IMAGE_NAME: catalog-api

jobs:
  build-test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4
      - uses: actions/setup-dotnet@v4
        with:
          dotnet-version: ${{ env.DOTNET_VERSION }}

      - name: Restore
        run: dotnet restore

      - name: Build
        run: dotnet build --configuration Release --no-restore

      - name: Unit tests
        run: dotnet test tests/Catalog.UnitTests --no-build --verbosity normal

      - name: Integration tests
        run: dotnet test tests/Catalog.IntegrationTests --no-build

      - name: Code coverage
        run: dotnet test --collect:"XPlat Code Coverage"

      - uses: codecov/codecov-action@v4

  security-scan:
    runs-on: ubuntu-latest
    needs: build-test
    steps:
      - uses: actions/checkout@v4
      - name: Dependency vulnerability scan
        run: dotnet list package --vulnerable --include-transitive
      - name: Static analysis
        uses: github/codeql-action/analyze@v3

  docker-publish:
    runs-on: ubuntu-latest
    needs: [build-test, security-scan]
    if: github.ref == 'refs/heads/main'
    steps:
      - uses: actions/checkout@v4
      - uses: docker/setup-buildx-action@v3
      - uses: docker/login-action@v3
        with:
          registry: ghcr.io
          username: ${{ github.actor }}
          password: ${{ secrets.GITHUB_TOKEN }}
      - uses: docker/build-push-action@v5
        with:
          push: true
          tags: ghcr.io/${{ github.repository }}/${{ env.IMAGE_NAME }}:${{ github.sha }}

  deploy-staging:
    runs-on: ubuntu-latest
    needs: docker-publish
    environment: staging
    steps:
      - name: Deploy to staging
        run: echo "kubectl set image / az webapp / ..."

  deploy-production:
    runs-on: ubuntu-latest
    needs: deploy-staging
    environment:
      name: production
      url: https://api.catalog.example.com
    steps:
      - name: Deploy to production
        run: echo "Promote staging image to production"
```

### Pipeline stages summary

1. **Restore & build** — `dotnet restore`, `dotnet build`.
2. **Test** — unit + integration + API contract tests.
3. **Quality gates** — coverage threshold, SonarQube/CodeQL.
4. **Security** — dependency scan, secrets scan, container scan (Trivy).
5. **Package** — Docker image, push to registry.
6. **Deploy staging** — automated.
7. **Deploy production** — manual approval gate.
8. **Post-deploy smoke tests** — `/health`, key endpoints.

---

## 11. Cross-Cutting Concerns

| Concern | Implementation |
|---|---|
| **Logging** | Serilog → console + Seq/Elastic; correlation IDs via middleware. |
| **Metrics** | OpenTelemetry → Prometheus / Application Insights. |
| **Tracing** | OpenTelemetry distributed tracing; trace IDs in error responses. |
| **Caching** | `IMemoryCache` for in-process; Redis for distributed. |
| **Validation** | FluentValidation registered as MediatR `ValidationBehavior`. |
| **Mapping** | Mapster (faster than AutoMapper) for entity ↔ DTO. |
| **Health** | `/health/live` and `/health/ready` endpoints. |
| **Migrations** | EF Core migrations applied at startup in non-prod, manually in prod. |

---

## 12. Tech Stack Summary

- **.NET 8 / 9** with C# 12+ (records, primary constructors, nullable reference types)
- **ASP.NET Core Minimal APIs** + **MediatR** for CQRS
- **Entity Framework Core 8** + **SQLite** (dev) / **PostgreSQL** or **SQL Server** (prod), with EF migrations
- **ASP.NET Core Identity** + **JWT bearer**
- **Blazor Server** + **Blazor WebAssembly**
- **FluentValidation**, **Mapster**, **Serilog**, **OpenTelemetry**
- **Docker** + **Kubernetes** (or Azure App Service)
- **GitHub Actions** for CI/CD
- **Redis** for distributed cache, **RabbitMQ** for domain events (optional)

---

## 13. Roadmap

1. Scaffold the solution and shared kernel (Domain primitives, Result type, errors).
2. Implement Identity + JWT + roles + login/refresh endpoints.
3. Build the **Boardgames** context end-to-end as the reference vertical.
4. Replicate the pattern for Movies, Books, Recipes, Computer Games.
5. Add Music Albums, TV Shows, Anime, Restaurants.
6. Add the Blazor admin UI, then the public WebAssembly catalog.
7. Wire up CI/CD, observability, and security scanning.
8. Open the public API (rate-limited, API keys for power users).
