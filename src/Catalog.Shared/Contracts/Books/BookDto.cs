namespace Catalog.Shared.Contracts.Books;

public sealed record BookDto(
    Guid Id,
    string Title,
    string Author,
    string Genre,
    string? Isbn,
    int? PublishedYear,
    int? Pages,
    string? Description,
    string? ImageUrl,
    double? Rating);
