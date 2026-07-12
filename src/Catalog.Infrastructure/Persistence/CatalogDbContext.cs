using Catalog.Application.Common;
using Catalog.Domain.Anime;
using Catalog.Domain.Boardgames;
using Catalog.Domain.Books;
using Catalog.Domain.Common;
using Catalog.Domain.ComputerGames;
using Catalog.Domain.Movies;
using Catalog.Domain.MusicAlbums;
using Catalog.Domain.Recipes;
using Catalog.Domain.Restaurants;
using Catalog.Domain.Scrum;
using Catalog.Domain.TvShows;
using Catalog.Infrastructure.Identity;
using MediatR;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Infrastructure.Persistence;

public sealed class CatalogDbContext
    : IdentityDbContext<AppUser, AppRole, Guid>, IUnitOfWork, IReadOnlyDbContext
{
    private readonly IPublisher _publisher;

    public CatalogDbContext(DbContextOptions<CatalogDbContext> options, IPublisher publisher) : base(options)
        => _publisher = publisher;

    public DbSet<Boardgame> Boardgames => Set<Boardgame>();
    public DbSet<Movie> Movies => Set<Movie>();
    public DbSet<Book> Books => Set<Book>();
    public DbSet<ComputerGame> ComputerGames => Set<ComputerGame>();
    public DbSet<Recipe> Recipes => Set<Recipe>();
    public DbSet<MusicAlbum> MusicAlbums => Set<MusicAlbum>();
    public DbSet<TvShow> TvShows => Set<TvShow>();
    public DbSet<AnimeSeries> AnimeSeries => Set<AnimeSeries>();
    public DbSet<Restaurant> Restaurants => Set<Restaurant>();
    public DbSet<LoginChallenge> LoginChallenges => Set<LoginChallenge>();

    public DbSet<ProjectRepository> ScrumRepositories => Set<ProjectRepository>();
    public DbSet<Backlog> ScrumBacklogs => Set<Backlog>();
    public DbSet<Board> ScrumBoards => Set<Board>();
    public DbSet<WorkItem> ScrumWorkItems => Set<WorkItem>();
    public DbSet<Sprint> ScrumSprints => Set<Sprint>();

    // IReadOnlyDbContext
    IQueryable<Boardgame> IReadOnlyDbContext.Boardgames => Boardgames.AsNoTracking();
    IQueryable<Movie> IReadOnlyDbContext.Movies => Movies.AsNoTracking();
    IQueryable<Book> IReadOnlyDbContext.Books => Books.AsNoTracking();
    IQueryable<ComputerGame> IReadOnlyDbContext.ComputerGames => ComputerGames.AsNoTracking();
    IQueryable<Recipe> IReadOnlyDbContext.Recipes => Recipes.AsNoTracking();
    IQueryable<ProjectRepository> IReadOnlyDbContext.ScrumRepositories => ScrumRepositories.AsNoTracking();
    IQueryable<Backlog> IReadOnlyDbContext.ScrumBacklogs => ScrumBacklogs.AsNoTracking();
    IQueryable<Board> IReadOnlyDbContext.ScrumBoards => ScrumBoards.AsNoTracking();
    IQueryable<WorkItem> IReadOnlyDbContext.ScrumWorkItems => ScrumWorkItems.AsNoTracking();
    IQueryable<Sprint> IReadOnlyDbContext.ScrumSprints => ScrumSprints.AsNoTracking();

    public override async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        var aggregates = ChangeTracker.Entries<AggregateRoot>()
            .Select(e => e.Entity)
            .Where(e => e.DomainEvents.Count > 0)
            .ToList();

        var domainEvents = aggregates.SelectMany(e => e.DomainEvents).ToList();
        foreach (var aggregate in aggregates)
            aggregate.ClearDomainEvents();

        var result = await base.SaveChangesAsync(ct);

        foreach (var domainEvent in domainEvents)
        {
            var notificationType = typeof(DomainEventNotification<>).MakeGenericType(domainEvent.GetType());
            var notification = (INotification)Activator.CreateInstance(notificationType, domainEvent)!;
            await _publisher.Publish(notification, ct);
        }

        return result;
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply all IEntityTypeConfiguration<> from this assembly.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CatalogDbContext).Assembly);

        // Rename Identity tables to a clearer prefix.
        modelBuilder.Entity<AppUser>().ToTable("AuthUsers");
        modelBuilder.Entity<AppRole>().ToTable("AuthRoles");
        modelBuilder.Entity<Microsoft.AspNetCore.Identity.IdentityUserRole<Guid>>().ToTable("AuthUserRoles");
        modelBuilder.Entity<Microsoft.AspNetCore.Identity.IdentityUserClaim<Guid>>().ToTable("AuthUserClaims");
        modelBuilder.Entity<Microsoft.AspNetCore.Identity.IdentityUserLogin<Guid>>().ToTable("AuthUserLogins");
        modelBuilder.Entity<Microsoft.AspNetCore.Identity.IdentityUserToken<Guid>>().ToTable("AuthUserTokens");
        modelBuilder.Entity<Microsoft.AspNetCore.Identity.IdentityRoleClaim<Guid>>().ToTable("AuthRoleClaims");

        // 2FA login challenges
        modelBuilder.Entity<LoginChallenge>(b =>
        {
            b.ToTable("LoginChallenges");
            b.HasKey(x => x.Id);
            b.Property(x => x.CodeHash).IsRequired().HasMaxLength(128);
            b.HasIndex(x => x.UserId);
            b.HasIndex(x => x.ExpiresUtc);
        });
    }
}
