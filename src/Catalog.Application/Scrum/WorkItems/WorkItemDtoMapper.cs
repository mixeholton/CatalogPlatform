using Catalog.Domain.Scrum;
using Catalog.Shared.Contracts.Scrum;

namespace Catalog.Application.Scrum.WorkItems;

public static class WorkItemDtoMapper
{
    public static WorkItemDto ToDto(WorkItem x) => new(
        x.Id, x.RepositoryId, x.BacklogId, x.Type.ToString(), x.Title, x.Description, x.Status, x.Priority.ToString(),
        x.StoryPoints, x.AssigneeUserId, x.Rank, x.CreatedUtc, x.UpdatedUtc, x.ParentId,
        x.PercentComplete, x.StartDateUtc, x.DueDateUtc, x.SprintId,
        x.Dependencies.Select(d => d.DependsOnWorkItemId).ToList());
}
