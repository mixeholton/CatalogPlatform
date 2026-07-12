using Catalog.Domain.Boardgames.Events;
using Catalog.Domain.Common;
using Catalog.Domain.Common.ValueObjects;

namespace Catalog.Domain.Boardgames;

public sealed class Boardgame : AggregateRoot
{
    public Guid Id { get; private set; }
    public string Title { get; private set; } = default!;
    public string Description { get; private set; } = default!;
    public PlayerRange Players { get; private set; } = default!;
    public TimeSpan PlayTime { get; private set; }
    public Money Price { get; private set; } = default!;
    public string? Designer { get; private set; }
    public string? Publisher { get; private set; }
    public int? YearPublished { get; private set; }
    public string? ImageUrl { get; private set; }
    public double? Rating { get; private set; }
    public string? ExternalId { get; private set; }
    public string? ExternalSource { get; private set; }
    public DateTime CreatedUtc { get; private set; }
    public DateTime? UpdatedUtc { get; private set; }

    private Boardgame() { }

    public static Boardgame Create(
        string title,
        string description,
        PlayerRange players,
        TimeSpan playTime,
        Money price,
        string? designer = null,
        string? publisher = null,
        int? yearPublished = null,
        string? imageUrl = null,
        double? rating = null,
        string? externalId = null,
        string? externalSource = null)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Title is required.");
        if (title.Length > 200)
            throw new DomainException("Title must be 200 characters or fewer.");
        if (playTime <= TimeSpan.Zero)
            throw new DomainException("Play time must be positive.");

        var bg = new Boardgame
        {
            Id = Guid.NewGuid(),
            Title = title.Trim(),
            Description = description?.Trim() ?? string.Empty,
            Players = players,
            PlayTime = playTime,
            Price = price,
            Designer = designer?.Trim(),
            Publisher = publisher?.Trim(),
            YearPublished = yearPublished,
            ImageUrl = imageUrl?.Trim(),
            Rating = rating,
            ExternalId = externalId,
            ExternalSource = externalSource,
            CreatedUtc = DateTime.UtcNow
        };

        bg.Raise(new BoardgameCreated(bg.Id, bg.Title));
        return bg;
    }

    public void UpdateDetails(string title, string description, PlayerRange players, TimeSpan playTime, string? designer, string? publisher)
    {
        if (string.IsNullOrWhiteSpace(title)) throw new DomainException("Title is required.");
        if (playTime <= TimeSpan.Zero) throw new DomainException("Play time must be positive.");

        Title = title.Trim();
        Description = description?.Trim() ?? string.Empty;
        Players = players;
        PlayTime = playTime;
        Designer = designer?.Trim();
        Publisher = publisher?.Trim();
        UpdatedUtc = DateTime.UtcNow;
    }

    public void Reprice(Money newPrice)
    {
        if (newPrice == Price) return;
        var old = Price;
        Price = newPrice;
        UpdatedUtc = DateTime.UtcNow;
        Raise(new BoardgameRepriced(Id, old, newPrice));
    }
}
