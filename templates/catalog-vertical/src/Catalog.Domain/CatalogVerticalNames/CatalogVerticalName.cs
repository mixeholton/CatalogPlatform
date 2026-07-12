using Catalog.Domain.Common;

namespace Catalog.Domain.CatalogVerticalNames;

public sealed class CatalogVerticalName : AggregateRoot
{
    public Guid Id { get; private set; }
    public string Title { get; private set; } = default!;
    public string? Description { get; private set; }
    public string? ImageUrl { get; private set; }
    public double? Rating { get; private set; }
    public int? Year { get; private set; }
    public string? Genre { get; private set; }
    public string? ExternalId { get; private set; }
    public string? ExternalSource { get; private set; }
    public DateTime CreatedUtc { get; private set; }
    public DateTime? UpdatedUtc { get; private set; }

    private CatalogVerticalName() { }

    public static CatalogVerticalName Create(
        string title,
        string? description = null,
        string? genre = null,
        int? year = null,
        string? imageUrl = null,
        double? rating = null,
        string? externalId = null,
        string? externalSource = null)
    {
        if (string.IsNullOrWhiteSpace(title)) throw new DomainException("Title is required.");
        if (title.Length > 200) throw new DomainException("Title must be 200 characters or fewer.");

        return new CatalogVerticalName
        {
            Id = Guid.NewGuid(),
            Title = title.Trim(),
            Description = description?.Trim(),
            Genre = genre?.Trim(),
            Year = year,
            ImageUrl = imageUrl?.Trim(),
            Rating = rating,
            ExternalId = externalId,
            ExternalSource = externalSource,
            CreatedUtc = DateTime.UtcNow
        };
    }

    public void Update(string title, string? description, string? genre, int? year)
    {
        if (string.IsNullOrWhiteSpace(title)) throw new DomainException("Title is required.");
        Title = title.Trim();
        Description = description?.Trim();
        Genre = genre?.Trim();
        Year = year;
        UpdatedUtc = DateTime.UtcNow;
    }
}
