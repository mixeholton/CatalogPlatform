using Catalog.Api.Endpoints;
using Catalog.Api.Endpoints.Scrum;
using Catalog.Api.Middleware;
using Catalog.Application;
using Catalog.Helpers.Server;
using Catalog.Infrastructure;
using Catalog.Infrastructure.Persistence;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.OpenApi.Models;
using Serilog;

// ── Bootstrap Serilog as early as possible ─────────────────────────
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog((ctx, cfg) => cfg
        .ReadFrom.Configuration(ctx.Configuration)
        .WriteTo.Console()
        .Enrich.FromLogContext());

    // ── Application + Infrastructure layers ────────────────────────
    builder.Services
        .AddApplication()
        .AddInfrastructure(builder.Configuration);

    // ── Helpers (server-side) ──────────────────────────────────────
    builder.Services.AddHttpContextAccessor();
    builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

    // ── Web stack ──────────────────────────────────────────────────
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(c =>
    {
        c.SwaggerDoc("v1", new OpenApiInfo
        {
            Title = "Catalog API",
            Version = "v1",
            Description = "Public API for the Catalog platform — boardgames, movies, books, recipes, and more."
        });

        var jwtScheme = new OpenApiSecurityScheme
        {
            Name = "Authorization",
            Description = "JWT Bearer token. Format: Bearer <token>",
            In = ParameterLocation.Header,
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            Reference = new OpenApiReference { Id = "Bearer", Type = ReferenceType.SecurityScheme }
        };
        c.AddSecurityDefinition("Bearer", jwtScheme);
        c.AddSecurityRequirement(new OpenApiSecurityRequirement { [jwtScheme] = Array.Empty<string>() });
    });

    builder.Services.Configure<JsonOptions>(opt =>
    {
        opt.SerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
        opt.SerializerOptions.DefaultIgnoreCondition =
            System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
    });

    builder.Services.AddCors(o => o.AddPolicy("Default", p =>
        p.WithOrigins(
            // Local development
            "https://localhost:5444", "http://localhost:5044",
            "https://localhost:5443", "http://localhost:5043",
            // Production custom domain
            "https://duckamentory.com",
            "https://www.duckamentory.com")
         .AllowAnyHeader().AllowAnyMethod().AllowCredentials()));

    // ── Build pipeline ─────────────────────────────────────────────
    var app = builder.Build();

    app.UseSerilogRequestLogging();
    app.UseMiddleware<ExceptionHandlingMiddleware>();

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "Catalog API v1");
            c.RoutePrefix = "swagger";
        });
    }

    app.UseHttpsRedirection();
    app.UseCors("Default");
    app.UseAuthentication();
    app.UseAuthorization();

    // ── Endpoints ──────────────────────────────────────────────────
    app.MapGet("/", () => Results.Redirect("/swagger"));
    app.MapGet("/health", () => Results.Ok(new { status = "ok", time = DateTime.UtcNow }))
       .WithTags("Health").AllowAnonymous();

    app.MapAuth();
    app.MapBoardgames();
    app.MapMovies();
    app.MapBooks();
    app.MapComputerGames();
    app.MapScrum();

    await DatabaseSeeder.SeedAsync(app.Services, includeImports: false);

    _ = Task.Run(async () =>
    {
        // Wait until the app has actually started so we don't compete with
        // the HTTP server warming up.
        await Task.Delay(TimeSpan.FromSeconds(5));
        try
        {
            using var scope = app.Services.CreateScope();
            var runner = scope.ServiceProvider
                .GetRequiredService<Catalog.Infrastructure.Imports.ICatalogImportRunner>();
            await runner.RunAsync();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Background importer run failed.");
        }
    });

    app.Run();
}
// HostAbortedException is thrown by the hosting infrastructure to unwind the
// entry point after the host is captured (e.g. WebApplicationFactory in tests,
// or `dotnet ef` at design time). Swallowing it hides the real host from the
// test harness ("entry point exited without ever building an IHost"), so let it
// propagate. Any other startup failure is logged fatally and rethrown so the
// process exits non-zero instead of pretending to have started cleanly.
catch (Exception ex) when (ex is not HostAbortedException)
{
    Log.Fatal(ex, "Catalog.Api failed to start.");
    throw;
}
finally
{
    Log.CloseAndFlush();
}

// Exposed for WebApplicationFactory<Program> in integration tests.
public partial class Program { }
