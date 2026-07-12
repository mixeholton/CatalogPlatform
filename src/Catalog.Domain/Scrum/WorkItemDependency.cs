namespace Catalog.Domain.Scrum;

public sealed class WorkItemDependency
{
    public Guid Id { get; private set; }
    public Guid DependsOnWorkItemId { get; private set; }
    public Guid AddedByUserId { get; private set; }
    public DateTime AddedUtc { get; private set; }

    private WorkItemDependency() { } // EF

    public WorkItemDependency(Guid dependsOnWorkItemId, Guid addedByUserId)
    {
        Id = Guid.NewGuid();
        DependsOnWorkItemId = dependsOnWorkItemId;
        AddedByUserId = addedByUserId;
        AddedUtc = DateTime.UtcNow;
    }
}
