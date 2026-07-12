using Catalog.Domain.Common;
using Catalog.Domain.Scrum.Events;

namespace Catalog.Domain.Scrum;

public sealed class WorkItem : AggregateRoot
{
    public Guid Id { get; private set; }
    public Guid RepositoryId { get; private set; }
    public Guid? BacklogId { get; private set; }
    public Guid? ParentId { get; private set; }
    public WorkItemType Type { get; private set; }
    public string Title { get; private set; } = default!;
    public string Description { get; private set; } = default!;
    public string Status { get; private set; } = default!;
    public WorkItemPriority Priority { get; private set; }
    public int? StoryPoints { get; private set; }
    public Guid? AssigneeUserId { get; private set; }
    public int Rank { get; private set; }
    public DateTime CreatedUtc { get; private set; }
    public DateTime? UpdatedUtc { get; private set; }
    public int PercentComplete { get; private set; }
    public DateTime? StartDateUtc { get; private set; }
    public DateTime? DueDateUtc { get; private set; }
    public Guid? SprintId { get; private set; }

    private readonly List<CommitLink> _commitLinks = new();
    public IReadOnlyList<CommitLink> CommitLinks => _commitLinks.AsReadOnly();

    private readonly List<WorkItemDependency> _dependencies = new();
    public IReadOnlyList<WorkItemDependency> Dependencies => _dependencies.AsReadOnly();

    private WorkItem() { } // EF

    public static WorkItem Create(
        Guid repositoryId,
        Guid? backlogId,
        WorkItemType type,
        string title,
        string description,
        string status,
        WorkItemPriority priority,
        int? storyPoints,
        Guid? assigneeUserId,
        int rank,
        int percentComplete = 0,
        DateTime? startDateUtc = null,
        DateTime? dueDateUtc = null,
        Guid? sprintId = null)
    {
        ValidateTitle(title);
        ValidateStatus(status);
        ValidateStoryPoints(storyPoints);
        ValidatePercentComplete(percentComplete);
        ValidateSchedule(startDateUtc, dueDateUtc);

        var item = new WorkItem
        {
            Id = Guid.NewGuid(),
            RepositoryId = repositoryId,
            BacklogId = backlogId,
            Type = type,
            Title = title.Trim(),
            Description = description?.Trim() ?? string.Empty,
            Status = status.Trim(),
            Priority = priority,
            StoryPoints = storyPoints,
            AssigneeUserId = assigneeUserId,
            Rank = rank,
            CreatedUtc = DateTime.UtcNow,
            PercentComplete = percentComplete,
            StartDateUtc = startDateUtc,
            DueDateUtc = dueDateUtc,
            SprintId = sprintId
        };

        item.Raise(new WorkItemCreated(item.Id, item.RepositoryId, item.Title));
        return item;
    }

    public void UpdateDetails(
        string title,
        string description,
        WorkItemType type,
        WorkItemPriority priority,
        int? storyPoints,
        Guid? assigneeUserId,
        Guid? backlogId)
    {
        ValidateTitle(title);
        ValidateStoryPoints(storyPoints);

        Title = title.Trim();
        Description = description?.Trim() ?? string.Empty;
        Type = type;
        Priority = priority;
        StoryPoints = storyPoints;
        AssigneeUserId = assigneeUserId;
        BacklogId = backlogId;
        UpdatedUtc = DateTime.UtcNow;

        Raise(new WorkItemUpdated(Id));
    }

    public void Move(string newStatus, int newRank)
    {
        ValidateStatus(newStatus);

        if (Status == newStatus.Trim() && Rank == newRank) return;

        var oldStatus = Status;
        Status = newStatus.Trim();
        Rank = newRank;
        UpdatedUtc = DateTime.UtcNow;

        Raise(new WorkItemMoved(Id, oldStatus, Status, Rank));
    }

    public void SetParent(Guid? parentId, WorkItemType? parentType)
    {
        if (parentId == ParentId) return;

        if (parentId == Id)
            throw new DomainException("A work item cannot be its own parent.");

        if (parentId.HasValue)
        {
            if (!parentType.HasValue || HierarchyRank(parentType.Value) >= HierarchyRank(Type))
                throw new DomainException($"A {parentType} cannot be a parent of a {Type}.");
        }

        ParentId = parentId;
        UpdatedUtc = DateTime.UtcNow;

        Raise(new WorkItemReparented(Id, ParentId));
    }

    public Guid AddCommitLink(string sha, string? message, string? url, string? author, DateTime? committedUtc, Guid addedByUserId)
    {
        var link = new CommitLink(sha, message, url, author, committedUtc, addedByUserId);
        _commitLinks.Add(link);
        UpdatedUtc = DateTime.UtcNow;

        Raise(new WorkItemCommitLinked(Id, link.Id, link.Sha));
        return link.Id;
    }

    public void RemoveCommitLink(Guid commitLinkId)
    {
        var link = _commitLinks.FirstOrDefault(x => x.Id == commitLinkId)
            ?? throw new KeyNotFoundException($"Commit link {commitLinkId} not found.");

        _commitLinks.Remove(link);
        UpdatedUtc = DateTime.UtcNow;

        Raise(new WorkItemCommitUnlinked(Id, commitLinkId));
    }

    public void SetPercentComplete(int percent)
    {
        ValidatePercentComplete(percent);

        if (PercentComplete == percent) return;

        PercentComplete = percent;
        UpdatedUtc = DateTime.UtcNow;

        Raise(new WorkItemProgressChanged(Id, PercentComplete));
    }

    public void SetSchedule(DateTime? startUtc, DateTime? dueUtc)
    {
        ValidateSchedule(startUtc, dueUtc);

        if (StartDateUtc == startUtc && DueDateUtc == dueUtc) return;

        StartDateUtc = startUtc;
        DueDateUtc = dueUtc;
        UpdatedUtc = DateTime.UtcNow;

        Raise(new WorkItemScheduleChanged(Id, StartDateUtc, DueDateUtc));
    }

    public void SetSprint(Guid? sprintId)
    {
        if (SprintId == sprintId) return;

        SprintId = sprintId;
        UpdatedUtc = DateTime.UtcNow;

        Raise(new WorkItemSprintChanged(Id, SprintId));
    }

    public Guid AddDependency(Guid dependsOnWorkItemId, Guid addedByUserId)
    {
        if (dependsOnWorkItemId == Id)
            throw new DomainException("A work item cannot depend on itself.");

        if (_dependencies.Any(d => d.DependsOnWorkItemId == dependsOnWorkItemId))
            throw new DomainException("Dependency already exists.");

        var dependency = new WorkItemDependency(dependsOnWorkItemId, addedByUserId);
        _dependencies.Add(dependency);
        UpdatedUtc = DateTime.UtcNow;

        Raise(new WorkItemDependencyAdded(Id, dependency.Id, dependsOnWorkItemId));
        return dependency.Id;
    }

    public void RemoveDependency(Guid dependencyId)
    {
        var dependency = _dependencies.FirstOrDefault(x => x.Id == dependencyId)
            ?? throw new KeyNotFoundException($"Dependency {dependencyId} not found.");

        _dependencies.Remove(dependency);
        UpdatedUtc = DateTime.UtcNow;

        Raise(new WorkItemDependencyRemoved(Id, dependencyId));
    }

    private static int HierarchyRank(WorkItemType type) => type switch
    {
        WorkItemType.Epic => 0,
        WorkItemType.Story => 1,
        _ => 2
    };

    private static void ValidateTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Title is required.");
        if (title.Length > 200)
            throw new DomainException("Title must be 200 characters or fewer.");
    }

    private static void ValidateStatus(string status)
    {
        if (string.IsNullOrWhiteSpace(status))
            throw new DomainException("Status is required.");
        if (status.Length > 50)
            throw new DomainException("Status must be 50 characters or fewer.");
    }

    private static void ValidateStoryPoints(int? storyPoints)
    {
        if (storyPoints is < 0)
            throw new DomainException("Story points cannot be negative.");
    }

    private static void ValidatePercentComplete(int percent)
    {
        if (percent is < 0 or > 100)
            throw new DomainException("Percent complete must be between 0 and 100.");
    }

    private static void ValidateSchedule(DateTime? startUtc, DateTime? dueUtc)
    {
        if (startUtc.HasValue && dueUtc.HasValue && dueUtc < startUtc)
            throw new DomainException("Due date must be on or after the start date.");
    }
}
