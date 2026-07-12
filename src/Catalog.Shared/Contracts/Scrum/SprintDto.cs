namespace Catalog.Shared.Contracts.Scrum;

public sealed record SprintDto(
    Guid Id,
    Guid RepositoryId,
    string Name,
    string Goal,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    DateTime CreatedUtc,
    DateTime? UpdatedUtc);

public sealed record CreateSprintRequest(string Name, string Goal, DateTime StartDateUtc, DateTime EndDateUtc);

public sealed record UpdateSprintRequest(string Name, string Goal, DateTime StartDateUtc, DateTime EndDateUtc);
