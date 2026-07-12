using Catalog.Domain.Anime;
using Catalog.Domain.Books;
using Catalog.Domain.ComputerGames;
using Catalog.Domain.Movies;
using Catalog.Domain.MusicAlbums;
using Catalog.Domain.Recipes;
using Catalog.Domain.Restaurants;
using Catalog.Domain.TvShows;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Catalog.Infrastructure.Persistence.Configurations;

public sealed class MovieConfiguration : IEntityTypeConfiguration<Movie>
{
    public void Configure(EntityTypeBuilder<Movie> b)
    {
        b.ToTable("Movies");
        b.HasKey(x => x.Id);
        b.Property(x => x.Title).IsRequired().HasMaxLength(200);
        b.Property(x => x.Director).IsRequired().HasMaxLength(120);
        b.Property(x => x.Genre).IsRequired().HasMaxLength(60);
        b.Property(x => x.Description).HasMaxLength(4000);
        b.Property(x => x.ImageUrl).HasMaxLength(500);
        b.Property(x => x.ExternalId).HasMaxLength(64);
        b.Property(x => x.ExternalSource).HasMaxLength(32);
        b.HasIndex(x => x.Title);
        b.HasIndex(x => new { x.ExternalSource, x.ExternalId });
        b.Ignore(x => x.DomainEvents);
    }
}

public sealed class BookConfiguration : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> b)
    {
        b.ToTable("Books");
        b.HasKey(x => x.Id);
        b.Property(x => x.Title).IsRequired().HasMaxLength(200);
        b.Property(x => x.Author).IsRequired().HasMaxLength(120);
        b.Property(x => x.Genre).IsRequired().HasMaxLength(60);
        b.Property(x => x.Isbn).HasMaxLength(20);
        b.Property(x => x.Description).HasMaxLength(4000);
        b.Property(x => x.ImageUrl).HasMaxLength(500);
        b.Property(x => x.ExternalId).HasMaxLength(64);
        b.Property(x => x.ExternalSource).HasMaxLength(32);
        b.HasIndex(x => x.Title);
        b.HasIndex(x => new { x.ExternalSource, x.ExternalId });
        b.Ignore(x => x.DomainEvents);
    }
}

public sealed class ComputerGameConfiguration : IEntityTypeConfiguration<ComputerGame>
{
    public void Configure(EntityTypeBuilder<ComputerGame> b)
    {
        b.ToTable("ComputerGames");
        b.HasKey(x => x.Id);
        b.Property(x => x.Title).IsRequired().HasMaxLength(200);
        b.Property(x => x.Studio).IsRequired().HasMaxLength(120);
        b.Property(x => x.Platform).IsRequired().HasMaxLength(60);
        b.Property(x => x.Genre).HasMaxLength(60);
        b.Property(x => x.Description).HasMaxLength(4000);
        b.Property(x => x.ImageUrl).HasMaxLength(500);
        b.Property(x => x.ExternalId).HasMaxLength(64);
        b.Property(x => x.ExternalSource).HasMaxLength(32);
        b.HasIndex(x => x.Title);
        b.HasIndex(x => new { x.ExternalSource, x.ExternalId });
        b.Ignore(x => x.DomainEvents);
    }
}

public sealed class RecipeConfiguration : IEntityTypeConfiguration<Recipe>
{
    public void Configure(EntityTypeBuilder<Recipe> b)
    {
        b.ToTable("Recipes");
        b.HasKey(x => x.Id);
        b.Property(x => x.Title).IsRequired().HasMaxLength(200);
        b.Property(x => x.Instructions).IsRequired();
        b.Property(x => x.Cuisine).HasMaxLength(60);
        b.Ignore(x => x.DomainEvents);
    }
}

public sealed class MusicAlbumConfiguration : IEntityTypeConfiguration<MusicAlbum>
{
    public void Configure(EntityTypeBuilder<MusicAlbum> b)
    {
        b.ToTable("MusicAlbums");
        b.HasKey(x => x.Id);
        b.Property(x => x.Title).IsRequired().HasMaxLength(200);
        b.Property(x => x.Artist).IsRequired().HasMaxLength(120);
        b.Property(x => x.Genre).HasMaxLength(60);
        b.Ignore(x => x.DomainEvents);
    }
}

public sealed class TvShowConfiguration : IEntityTypeConfiguration<TvShow>
{
    public void Configure(EntityTypeBuilder<TvShow> b)
    {
        b.ToTable("TvShows");
        b.HasKey(x => x.Id);
        b.Property(x => x.Title).IsRequired().HasMaxLength(200);
        b.Property(x => x.Network).IsRequired().HasMaxLength(120);
        b.Property(x => x.Genre).HasMaxLength(60);
        b.Ignore(x => x.DomainEvents);
    }
}

public sealed class AnimeSeriesConfiguration : IEntityTypeConfiguration<AnimeSeries>
{
    public void Configure(EntityTypeBuilder<AnimeSeries> b)
    {
        b.ToTable("AnimeSeries");
        b.HasKey(x => x.Id);
        b.Property(x => x.Title).IsRequired().HasMaxLength(200);
        b.Property(x => x.Studio).IsRequired().HasMaxLength(120);
        b.Property(x => x.Genre).HasMaxLength(60);
        b.Ignore(x => x.DomainEvents);
    }
}

public sealed class RestaurantConfiguration : IEntityTypeConfiguration<Restaurant>
{
    public void Configure(EntityTypeBuilder<Restaurant> b)
    {
        b.ToTable("Restaurants");
        b.HasKey(x => x.Id);
        b.Property(x => x.Name).IsRequired().HasMaxLength(200);
        b.Property(x => x.Cuisine).IsRequired().HasMaxLength(60);
        b.Property(x => x.City).IsRequired().HasMaxLength(120);
        b.Property(x => x.Address).HasMaxLength(300);
        b.Ignore(x => x.DomainEvents);
    }
}
