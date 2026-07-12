using Catalog.Domain.Common;

namespace Catalog.Domain.Movies;

public sealed class Movie : AggregateRoot
{
    public Guid Id { get; private set; }
    public string Title { get; private set; } = default!;
    public string Director { get; private set; } = default!;
    public int ReleaseYear { get; private set; }
    public TimeSpan Runtime { get; private set; }
    public string Genre { get; private set; } = default!;
    public string? Description { get; private set; }
    public string? ImageUrl { get; private set; }
    public double? Rating { get; private set; }
    public string? ExternalId { get; private set; }
    public string? ExternalSource { get; private set; }
    public DateTime CreatedUtc { get; private set; }
    public DateTime? UpdatedUtc { get; private set; }

    private Movie() { }

    public static Movie Create(
        string title,
        string director,
        int releaseYear,
        TimeSpan runtime,
        string genre,
        string? description = null,
        string? imageUrl = null,
        double? rating = null,
        string? externalId = null,
        string? externalSource = null)
    {
        if (string.IsNullOrWhiteSpace(title)) throw new DomainException("Title is required.");
        if (string.IsNullOrWhiteSpace(director)) throw new DomainException("Director is required.");
        if (releaseYear < 1888 || releaseYear > DateTime.UtcNow.Year + 5)
            throw new DomainException("Release year out of valid range.");
        if (runtime <= TimeSpan.Zero) throw new DomainException("Runtime must be positive.");

        return new Movie
        {
            Id = Guid.NewGuid(),
            Title = title.Trim(),
            Director = director.Trim(),
            ReleaseYear = releaseYear,
            Runtime = runtime,
            Genre = genre.Trim(),
            Description = description?.Trim(),
            ImageUrl = imageUrl?.Trim(),
            Rating = rating,
            ExternalId = externalId,
            ExternalSource = externalSource,
            CreatedUtc = DateTime.UtcNow
        };
    }

    public void Update(string title, string director, int releaseYear, TimeSpan runtime, string genre, string? description)
    {
        if (string.IsNullOrWhiteSpace(title)) throw new DomainException("Title is required.");
        Title = title.Trim();
        Director = director.Trim();
        ReleaseYear = releaseYear;
        Runtime = runtime;
        Genre = genre.Trim();
        Description = description?.Trim();
        UpdatedUtc = DateTime.UtcNow;
    }
}
