using Catalog.Domain.Common;

namespace Catalog.Domain.MusicAlbums;

public sealed class MusicAlbum : AggregateRoot
{
    public Guid Id { get; private set; }
    public string Title { get; private set; } = default!;
    public string Artist { get; private set; } = default!;
    public int ReleaseYear { get; private set; }
    public int TrackCount { get; private set; }
    public string? Genre { get; private set; }
    public DateTime CreatedUtc { get; private set; }

    private MusicAlbum() { }

    public static MusicAlbum Create(string title, string artist, int releaseYear, int trackCount, string? genre = null)
    {
        if (string.IsNullOrWhiteSpace(title)) throw new DomainException("Title is required.");
        if (string.IsNullOrWhiteSpace(artist)) throw new DomainException("Artist is required.");
        if (trackCount < 1) throw new DomainException("Track count must be at least 1.");

        return new MusicAlbum
        {
            Id = Guid.NewGuid(),
            Title = title.Trim(),
            Artist = artist.Trim(),
            ReleaseYear = releaseYear,
            TrackCount = trackCount,
            Genre = genre?.Trim(),
            CreatedUtc = DateTime.UtcNow
        };
    }
}
