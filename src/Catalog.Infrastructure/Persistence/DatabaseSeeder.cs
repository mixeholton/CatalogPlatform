using Catalog.Domain.Anime;
using Catalog.Domain.Boardgames;
using Catalog.Domain.Books;
using Catalog.Domain.ComputerGames;
using Catalog.Domain.Common.ValueObjects;
using Catalog.Domain.Movies;
using Catalog.Domain.MusicAlbums;
using Catalog.Domain.Recipes;
using Catalog.Domain.Restaurants;
using Catalog.Domain.Scrum;
using Catalog.Domain.TvShows;
using Catalog.Infrastructure.Identity;
using Catalog.Infrastructure.Imports;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Catalog.Infrastructure.Persistence;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(IServiceProvider services, bool includeImports = true)
    {
        using var scope = services.CreateScope();
        var sp = scope.ServiceProvider;

        var db = sp.GetRequiredService<CatalogDbContext>();
        var logger = sp.GetRequiredService<ILoggerFactory>().CreateLogger("Seed");

        var hasMigrations = db.Database.GetMigrations().Any();
        if (hasMigrations)
        {
            await db.Database.MigrateAsync();
            logger.LogInformation("Applied EF migrations.");
        }
        else
        {
            await db.Database.EnsureCreatedAsync();
            logger.LogInformation("Created schema from model (no migrations present).");
        }

        await SeedRolesAsync(sp);
        await SeedAdminAsync(sp);
        await SeedFallbackCatalogAsync(db, logger);
        await SeedScrumSampleDataAsync(sp, db, logger);

        // Importers can take minutes — only run inline when explicitly requested
        // (e.g., for tests). The web app kicks them off in the background.
        if (includeImports)
        {
            var importRunner = sp.GetRequiredService<ICatalogImportRunner>();
            await importRunner.RunAsync();
        }
    }

    private static async Task SeedRolesAsync(IServiceProvider sp)
    {
        var roleMgr = sp.GetRequiredService<RoleManager<AppRole>>();
        foreach (var role in Roles.All)
        {
            if (!await roleMgr.RoleExistsAsync(role))
                await roleMgr.CreateAsync(new AppRole(role));
        }
    }

    private static async Task SeedAdminAsync(IServiceProvider sp)
    {
        var userMgr = sp.GetRequiredService<UserManager<AppUser>>();
        const string email = "admin@catalog.local";

        if (await userMgr.FindByEmailAsync(email) is not null) return;

        var admin = new AppUser
        {
            Id = Guid.NewGuid(),
            UserName = "admin",
            Email = email,
            EmailConfirmed = true
        };

        var res = await userMgr.CreateAsync(admin, "Admin#12345");
        if (res.Succeeded)
        {
            await userMgr.AddToRoleAsync(admin, Roles.Admin);
            // Demo nicely: 2FA on for the admin so the flow is visible.
            await userMgr.SetTwoFactorEnabledAsync(admin, true);
        }
    }

    /// <summary>
    /// Minimal local seed — runs always so the app has *something* to show even
    /// when the external APIs are unreachable or unconfigured. The 4 main
    /// catalogs (boardgames, movies, books, computer games) are heavily
    /// expanded by the importers below.
    /// </summary>
    private static async Task SeedFallbackCatalogAsync(CatalogDbContext db, ILogger logger)
    {
        if (!await db.Boardgames.AnyAsync())
        {
            db.Boardgames.AddRange(
                Boardgame.Create("Catan", "Trade, build, settle.",
                    new PlayerRange(3, 4), TimeSpan.FromMinutes(75), Money.Eur(45m),
                    "Klaus Teuber", "Kosmos", 1995),
                Boardgame.Create("Wingspan", "Birds, dice, engine-building.",
                    new PlayerRange(1, 5), TimeSpan.FromMinutes(70), Money.Eur(60m),
                    "Elizabeth Hargrave", "Stonemaier Games", 2019)
            );
        }

        if (!await db.Movies.AnyAsync())
        {
            db.Movies.AddRange(
                Movie.Create("Arrival", "Denis Villeneuve", 2016, TimeSpan.FromMinutes(116), "Sci-Fi",
                    "Linguist makes first contact."),
                Movie.Create("Parasite", "Bong Joon-ho", 2019, TimeSpan.FromMinutes(132), "Thriller",
                    "Class warfare in Seoul.")
            );
        }

        if (!await db.Books.AnyAsync())
        {
            db.Books.AddRange(
                Book.Create("Dune", "Frank Herbert", "Sci-Fi",
                    "978-0441172719", 1965, 412, "Spice melange and desert empires."),
                Book.Create("The Pragmatic Programmer", "Andy Hunt & Dave Thomas", "Tech",
                    "978-0135957059", 1999, 320)
            );
        }

        if (!await db.ComputerGames.AnyAsync())
        {
            db.ComputerGames.AddRange(
                ComputerGame.Create("Hades", "Supergiant Games", "PC", 2020, "Roguelike",
                    "Battle out of the Underworld."),
                ComputerGame.Create("Hollow Knight", "Team Cherry", "PC", 2017, "Metroidvania")
            );
        }

        if (!await db.Recipes.AnyAsync())
            db.Recipes.Add(Recipe.Create("Carbonara",
                "1) Cook pasta. 2) Whisk eggs + pecorino. 3) Render guanciale. 4) Combine off heat.",
                2, TimeSpan.FromMinutes(10), TimeSpan.FromMinutes(15), "Italian"));

        if (!await db.MusicAlbums.AnyAsync())
            db.MusicAlbums.Add(MusicAlbum.Create("In Rainbows", "Radiohead", 2007, 10, "Alt Rock"));

        if (!await db.TvShows.AnyAsync())
            db.TvShows.Add(TvShow.Create("Severance", "Apple TV+", 2022, 2, null, "Sci-Fi"));

        if (!await db.AnimeSeries.AnyAsync())
            db.AnimeSeries.Add(AnimeSeries.Create("Cowboy Bebop", "Sunrise", 1998, 26, "Space Western"));

        if (!await db.Restaurants.AnyAsync())
            db.Restaurants.Add(Restaurant.Create("Noma", "New Nordic", "Copenhagen", 4, "Refshalevej 96"));

        await db.SaveChangesAsync();
        logger.LogInformation("Local fallback catalog seeded.");
    }

    /// <summary>
    /// Seeds a sample Scrum repository (board + backlog + work items) owned by
    /// the seeded admin user, so the /scrum pages have something to show.
    /// </summary>
    private static async Task SeedScrumSampleDataAsync(IServiceProvider sp, CatalogDbContext db, ILogger logger)
    {
        if (await db.ScrumRepositories.AnyAsync()) return;

        var userMgr = sp.GetRequiredService<UserManager<AppUser>>();
        var admin = await userMgr.FindByEmailAsync("admin@catalog.local");
        if (admin is null) return;

        var repo = ProjectRepository.Create(
            "Catalog Platform",
            "catalog-platform",
            "Sample project for the Scrum module.",
            admin.Id);

        var board = Board.Create(repo.Id, "Sprint Board", "Default Kanban board.", new[]
        {
            new BoardColumn("todo", "To Do", 0),
            new BoardColumn("in-progress", "In Progress", 1, 3),
            new BoardColumn("review", "Review", 2, 2),
            new BoardColumn("done", "Done", 3)
        });

        var backlog = Backlog.Create(repo.Id, "Product Backlog", "Prioritized list of upcoming work.");

        var sprintStart = DateTime.UtcNow.Date;
        var sprintEnd = sprintStart.AddDays(14);
        var sprint = Sprint.Create(repo.Id, "Sprint 1", "Ship the Scrum module timeline view.", sprintStart, sprintEnd);

        var epic = WorkItem.Create(repo.Id, backlog.Id, WorkItemType.Epic, "Launch Scrum module",
            "Deliver repositories, backlogs and boards.", "todo", WorkItemPriority.High, null, admin.Id, 0);
        var story = WorkItem.Create(repo.Id, backlog.Id, WorkItemType.Story, "Design Kanban board UI",
            "Custom columns with WIP limits.", "in-progress", WorkItemPriority.Medium, 5, admin.Id, 0,
            percentComplete: 40, startDateUtc: sprintStart, dueDateUtc: sprintStart.AddDays(6), sprintId: sprint.Id);
        var task = WorkItem.Create(repo.Id, backlog.Id, WorkItemType.Task, "Set up CI pipeline",
            "Run build and tests on push.", "todo", WorkItemPriority.Low, 2, null, 1,
            percentComplete: 10, startDateUtc: sprintStart.AddDays(2), dueDateUtc: sprintStart.AddDays(9), sprintId: sprint.Id);
        var bug = WorkItem.Create(repo.Id, backlog.Id, WorkItemType.Bug, "Fix login redirect loop",
            "Users get stuck redirecting after 2FA.", "review", WorkItemPriority.Critical, 1, admin.Id, 0,
            percentComplete: 0);

        story.SetParent(epic.Id, WorkItemType.Epic);
        task.SetParent(story.Id, WorkItemType.Story);
        bug.SetParent(epic.Id, WorkItemType.Epic);

        bug.AddCommitLink("a1b2c3d", "Fix redirect loop after 2FA", null, "Ada Lovelace", DateTime.UtcNow.AddDays(-1), admin.Id);

        task.AddDependency(story.Id, admin.Id);

        var items = new[] { epic, story, task, bug };

        db.ScrumRepositories.Add(repo);
        db.ScrumBoards.Add(board);
        db.ScrumBacklogs.Add(backlog);
        db.ScrumSprints.Add(sprint);
        db.ScrumWorkItems.AddRange(items);

        await db.SaveChangesAsync();
        logger.LogInformation("Sample Scrum repository seeded.");
    }
}
