using Catalog.Domain.Common;

namespace Catalog.Domain.Scrum.Events;

public sealed record RepositoryCreated(Guid RepositoryId, string Name, Guid OwnerUserId) : IDomainEvent;

public sealed record BacklogCreated(Guid BacklogId, Guid RepositoryId, string Name) : IDomainEvent;

public sealed record BoardCreated(Guid BoardId, Guid RepositoryId, string Name) : IDomainEvent;

public sealed record WorkItemCreated(Guid WorkItemId, Guid RepositoryId, string Title) : IDomainEvent;

public sealed record WorkItemUpdated(Guid WorkItemId) : IDomainEvent;

public sealed record WorkItemMoved(Guid WorkItemId, string OldStatus, string NewStatus, int NewRank) : IDomainEvent;

public sealed record WorkItemReparented(Guid WorkItemId, Guid? ParentId) : IDomainEvent;

public sealed record WorkItemCommitLinked(Guid WorkItemId, Guid CommitLinkId, string Sha) : IDomainEvent;

public sealed record WorkItemCommitUnlinked(Guid WorkItemId, Guid CommitLinkId) : IDomainEvent;

public sealed record WorkItemProgressChanged(Guid WorkItemId, int PercentComplete) : IDomainEvent;

public sealed record WorkItemScheduleChanged(Guid WorkItemId, DateTime? StartDateUtc, DateTime? DueDateUtc) : IDomainEvent;

public sealed record WorkItemSprintChanged(Guid WorkItemId, Guid? SprintId) : IDomainEvent;

public sealed record WorkItemDependencyAdded(Guid WorkItemId, Guid DependencyId, Guid DependsOnWorkItemId) : IDomainEvent;

public sealed record WorkItemDependencyRemoved(Guid WorkItemId, Guid DependencyId) : IDomainEvent;

public sealed record SprintCreated(Guid SprintId, Guid RepositoryId, string Name) : IDomainEvent;

public sealed record SprintUpdated(Guid SprintId) : IDomainEvent;
