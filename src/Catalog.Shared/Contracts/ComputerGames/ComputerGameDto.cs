namespace Catalog.Shared.Contracts.ComputerGames;

public sealed record ComputerGameDto(
    Guid Id,
    string Title,
    string Studio,
    string Platform,
    int ReleaseYear,
    string? Genre,
    string? Description,
    string? ImageUrl,
    double? Rating);
