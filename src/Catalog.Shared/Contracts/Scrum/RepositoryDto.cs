namespace Catalog.Shared.Contracts.Scrum;

public sealed record RepositoryDto(
    Guid Id,
    string Name,
    string Key,
    string Description,
    Guid OwnerUserId,
    DateTime CreatedUtc,
    DateTime? UpdatedUtc,
    int BacklogCount,
    int BoardCount);

public sealed record RepositoryDetailDto(
    Guid Id,
    string Name,
    string Key,
    string Description,
    Guid OwnerUserId,
    DateTime CreatedUtc,
    DateTime? UpdatedUtc,
    IReadOnlyList<BacklogDto> Backlogs,
    IReadOnlyList<BoardDto> Boards);

public sealed record CreateRepositoryRequest(string Name, string Key, string Description);

public sealed record UpdateRepositoryRequest(string Name, string Description);
