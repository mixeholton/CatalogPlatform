namespace Catalog.Shared.Contracts.Scrum;

public sealed record WorkItemDto(
    Guid Id,
    Guid RepositoryId,
    Guid? BacklogId,
    string Type,
    string Title,
    string Description,
    string Status,
    string Priority,
    int? StoryPoints,
    Guid? AssigneeUserId,
    int Rank,
    DateTime CreatedUtc,
    DateTime? UpdatedUtc,
    Guid? ParentId,
    int PercentComplete,
    DateTime? StartDateUtc,
    DateTime? DueDateUtc,
    Guid? SprintId,
    IReadOnlyList<Guid> DependsOnIds);

public sealed record CreateWorkItemRequest(
    Guid? BacklogId,
    string Type,
    string Title,
    string Description,
    string Status,
    string Priority,
    int? StoryPoints,
    Guid? AssigneeUserId,
    Guid? ParentId,
    Guid? SprintId,
    DateTime? StartDateUtc,
    DateTime? DueDateUtc,
    int PercentComplete);

public sealed record UpdateWorkItemRequest(
    string Title,
    string Description,
    string Type,
    string Priority,
    int? StoryPoints,
    Guid? AssigneeUserId,
    Guid? BacklogId,
    Guid? ParentId,
    Guid? SprintId,
    DateTime? StartDateUtc,
    DateTime? DueDateUtc,
    int PercentComplete);

public sealed record MoveWorkItemRequest(string NewStatus, int NewRank);

public sealed record CommitLinkDto(
    Guid Id,
    string Sha,
    string? Message,
    string? Url,
    string? Author,
    DateTime? CommittedUtc,
    Guid AddedByUserId,
    DateTime AddedUtc);

public sealed record WorkItemDependencyDto(
    Guid Id,
    Guid DependsOnWorkItemId,
    string DependsOnTitle,
    string DependsOnStatus);

public sealed record AddDependencyRequest(Guid DependsOnWorkItemId);

public sealed record WorkItemDetailDto(
    WorkItemDto Item,
    string? ParentTitle,
    IReadOnlyList<WorkItemDto> Children,
    IReadOnlyList<CommitLinkDto> CommitLinks,
    IReadOnlyList<WorkItemDependencyDto> Dependencies);

public sealed record AddCommitLinkRequest(
    string Sha,
    string? Message,
    string? Url,
    string? Author,
    DateTime? CommittedUtc);
