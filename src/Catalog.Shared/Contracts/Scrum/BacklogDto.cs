namespace Catalog.Shared.Contracts.Scrum;

public sealed record BacklogDto(
    Guid Id,
    Guid RepositoryId,
    string Name,
    string Description,
    DateTime CreatedUtc,
    int ItemCount);

public sealed record CreateBacklogRequest(string Name, string Description);

public sealed record UpdateBacklogRequest(string Name, string Description);
