using Catalog.Domain.Common;

namespace Catalog.Domain.Books;

public sealed class Book : AggregateRoot
{
    public Guid Id { get; private set; }
    public string Title { get; private set; } = default!;
    public string Author { get; private set; } = default!;
    public string? Isbn { get; private set; }
    public int? PublishedYear { get; private set; }
    public int? Pages { get; private set; }
    public string Genre { get; private set; } = default!;
    public string? Description { get; private set; }
    public string? ImageUrl { get; private set; }
    public double? Rating { get; private set; }
    public string? ExternalId { get; private set; }
    public string? ExternalSource { get; private set; }
    public DateTime CreatedUtc { get; private set; }
    public DateTime? UpdatedUtc { get; private set; }

    private Book() { }

    public static Book Create(
        string title,
        string author,
        string genre,
        string? isbn = null,
        int? publishedYear = null,
        int? pages = null,
        string? description = null,
        string? imageUrl = null,
        double? rating = null,
        string? externalId = null,
        string? externalSource = null)
    {
        if (string.IsNullOrWhiteSpace(title)) throw new DomainException("Title is required.");
        if (string.IsNullOrWhiteSpace(author)) throw new DomainException("Author is required.");

        return new Book
        {
            Id = Guid.NewGuid(),
            Title = title.Trim(),
            Author = author.Trim(),
            Isbn = isbn?.Trim(),
            PublishedYear = publishedYear,
            Pages = pages,
            Genre = (genre ?? "Uncategorized").Trim(),
            Description = description?.Trim(),
            ImageUrl = imageUrl?.Trim(),
            Rating = rating,
            ExternalId = externalId,
            ExternalSource = externalSource,
            CreatedUtc = DateTime.UtcNow
        };
    }

    public void Update(string title, string author, string genre, string? isbn, int? publishedYear, int? pages, string? description)
    {
        if (string.IsNullOrWhiteSpace(title)) throw new DomainException("Title is required.");
        Title = title.Trim();
        Author = author.Trim();
        Genre = (genre ?? "Uncategorized").Trim();
        Isbn = isbn?.Trim();
        PublishedYear = publishedYear;
        Pages = pages;
        Description = description?.Trim();
        UpdatedUtc = DateTime.UtcNow;
    }
}
