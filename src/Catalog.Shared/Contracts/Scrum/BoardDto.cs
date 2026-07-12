namespace Catalog.Shared.Contracts.Scrum;

public sealed record BoardColumnDto(string Key, string Name, int Order, int? WipLimit);

public sealed record BoardDto(
    Guid Id,
    Guid RepositoryId,
    string Name,
    string Description,
    DateTime CreatedUtc,
    IReadOnlyList<BoardColumnDto> Columns);

public sealed record BoardColumnWithItemsDto(
    string Key,
    string Name,
    int Order,
    int? WipLimit,
    IReadOnlyList<WorkItemDto> Items);

public sealed record BoardDetailDto(
    Guid Id,
    Guid RepositoryId,
    string Name,
    string Description,
    IReadOnlyList<BoardColumnWithItemsDto> Columns);

public sealed record CreateBoardRequest(string Name, string Description, IReadOnlyList<BoardColumnDto> Columns);

public sealed record UpdateBoardRequest(string Name, string Description);

public sealed record UpdateBoardColumnsRequest(IReadOnlyList<BoardColumnDto> Columns);
