namespace Catalog.Shared.Contracts.Movies;

public sealed record MovieDto(
    Guid Id,
    string Title,
    string Director,
    int ReleaseYear,
    int RuntimeMinutes,
    string Genre,
    string? Description,
    string? ImageUrl,
    double? Rating);
