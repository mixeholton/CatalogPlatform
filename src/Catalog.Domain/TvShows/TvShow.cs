using Catalog.Domain.Common;

namespace Catalog.Domain.TvShows;

public sealed class TvShow : AggregateRoot
{
    public Guid Id { get; private set; }
    public string Title { get; private set; } = default!;
    public string Network { get; private set; } = default!;
    public int FirstAirYear { get; private set; }
    public int? LastAirYear { get; private set; }
    public int Seasons { get; private set; }
    public string? Genre { get; private set; }
    public DateTime CreatedUtc { get; private set; }

    private TvShow() { }

    public static TvShow Create(string title, string network, int firstAirYear, int seasons, int? lastAirYear = null, string? genre = null)
    {
        if (string.IsNullOrWhiteSpace(title)) throw new DomainException("Title is required.");
        if (string.IsNullOrWhiteSpace(network)) throw new DomainException("Network is required.");
        if (seasons < 1) throw new DomainException("Seasons must be at least 1.");

        return new TvShow
        {
            Id = Guid.NewGuid(),
            Title = title.Trim(),
            Network = network.Trim(),
            FirstAirYear = firstAirYear,
            LastAirYear = lastAirYear,
            Seasons = seasons,
            Genre = genre?.Trim(),
            CreatedUtc = DateTime.UtcNow
        };
    }
}
