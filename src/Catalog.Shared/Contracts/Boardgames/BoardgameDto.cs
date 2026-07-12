namespace Catalog.Shared.Contracts.Boardgames;

public sealed record BoardgameDto(
    Guid Id,
    string Title,
    string Description,
    int MinPlayers,
    int MaxPlayers,
    int PlayTimeMinutes,
    decimal Price,
    string Currency,
    string? Designer,
    string? Publisher,
    int? YearPublished,
    string? ImageUrl,
    double? Rating);

public sealed record CreateBoardgameRequest(
    string Title,
    string Description,
    int MinPlayers,
    int MaxPlayers,
    int PlayTimeMinutes,
    decimal Price,
    string Currency,
    string? Designer,
    string? Publisher);

public sealed record UpdateBoardgameRequest(
    string Title,
    string Description,
    int MinPlayers,
    int MaxPlayers,
    int PlayTimeMinutes,
    string? Designer,
    string? Publisher);

public sealed record RepriceBoardgameRequest(decimal Price, string Currency);
