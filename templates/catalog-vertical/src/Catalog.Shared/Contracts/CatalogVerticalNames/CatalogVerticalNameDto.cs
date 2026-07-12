namespace Catalog.Shared.Contracts.CatalogVerticalNames;

public sealed record CatalogVerticalNameDto(
    Guid Id,
    string Title,
    string? Description,
    string? Genre,
    int? Year,
    string? ImageUrl,
    double? Rating);
