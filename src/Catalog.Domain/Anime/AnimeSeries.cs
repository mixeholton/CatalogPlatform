using Catalog.Domain.Common;

namespace Catalog.Domain.Anime;

public sealed class AnimeSeries : AggregateRoot
{
    public Guid Id { get; private set; }
    public string Title { get; private set; } = default!;
    public string Studio { get; private set; } = default!;
    public int ReleaseYear { get; private set; }
    public int Episodes { get; private set; }
    public string? Genre { get; private set; }
    public DateTime CreatedUtc { get; private set; }

    private AnimeSeries() { }

    public static AnimeSeries Create(string title, string studio, int releaseYear, int episodes, string? genre = null)
    {
        if (string.IsNullOrWhiteSpace(title)) throw new DomainException("Title is required.");
        if (string.IsNullOrWhiteSpace(studio)) throw new DomainException("Studio is required.");
        if (episodes < 1) throw new DomainException("Episodes must be at least 1.");

        return new AnimeSeries
        {
            Id = Guid.NewGuid(),
            Title = title.Trim(),
            Studio = studio.Trim(),
            ReleaseYear = releaseYear,
            Episodes = episodes,
            Genre = genre?.Trim(),
            CreatedUtc = DateTime.UtcNow
        };
    }
}
