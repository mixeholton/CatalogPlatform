using Catalog.Domain.Common;

namespace Catalog.Domain.ComputerGames;

public sealed class ComputerGame : AggregateRoot
{
    public Guid Id { get; private set; }
    public string Title { get; private set; } = default!;
    public string Studio { get; private set; } = default!;
    public string Platform { get; private set; } = default!;
    public int ReleaseYear { get; private set; }
    public string? Genre { get; private set; }
    public string? Description { get; private set; }
    public string? ImageUrl { get; private set; }
    public double? Rating { get; private set; }
    public string? ExternalId { get; private set; }
    public string? ExternalSource { get; private set; }
    public DateTime CreatedUtc { get; private set; }
    public DateTime? UpdatedUtc { get; private set; }

    private ComputerGame() { }

    public static ComputerGame Create(
        string title,
        string studio,
        string platform,
        int releaseYear,
        string? genre = null,
        string? description = null,
        string? imageUrl = null,
        double? rating = null,
        string? externalId = null,
        string? externalSource = null)
    {
        if (string.IsNullOrWhiteSpace(title)) throw new DomainException("Title is required.");
        if (string.IsNullOrWhiteSpace(studio)) throw new DomainException("Studio is required.");
        if (string.IsNullOrWhiteSpace(platform)) throw new DomainException("Platform is required.");

        return new ComputerGame
        {
            Id = Guid.NewGuid(),
            Title = title.Trim(),
            Studio = studio.Trim(),
            Platform = platform.Trim(),
            ReleaseYear = releaseYear,
            Genre = genre?.Trim(),
            Description = description?.Trim(),
            ImageUrl = imageUrl?.Trim(),
            Rating = rating,
            ExternalId = externalId,
            ExternalSource = externalSource,
            CreatedUtc = DateTime.UtcNow
        };
    }

    public void Update(string title, string studio, string platform, int releaseYear, string? genre, string? description)
    {
        if (string.IsNullOrWhiteSpace(title)) throw new DomainException("Title is required.");
        Title = title.Trim();
        Studio = studio.Trim();
        Platform = platform.Trim();
        ReleaseYear = releaseYear;
        Genre = genre?.Trim();
        Description = description?.Trim();
        UpdatedUtc = DateTime.UtcNow;
    }
}
