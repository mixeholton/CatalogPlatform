using Catalog.Application.Common;
using Catalog.Domain.Common;
using Catalog.Domain.Scrum;
using FluentValidation;
using MediatR;

namespace Catalog.Application.Scrum.WorkItems.Commands;

public sealed record UpdateWorkItemCommand(
    Guid Id,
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
    int PercentComplete,
    Guid CurrentUserId,
    IReadOnlyCollection<string> CurrentUserRoles) : IRequest;

public sealed class UpdateWorkItemValidator : AbstractValidator<UpdateWorkItemCommand>
{
    public UpdateWorkItemValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).NotNull().MaximumLength(4000);
        RuleFor(x => x.Type).Must(v => Enum.TryParse<WorkItemType>(v, true, out _))
            .WithMessage("Type must be one of: Epic, Story, Task, Bug.");
        RuleFor(x => x.Priority).Must(v => Enum.TryParse<WorkItemPriority>(v, true, out _))
            .WithMessage("Priority must be one of: Low, Medium, High, Critical.");
        RuleFor(x => x.StoryPoints).GreaterThanOrEqualTo(0).When(x => x.StoryPoints.HasValue);
        RuleFor(x => x.PercentComplete).InclusiveBetween(0, 100);
        RuleFor(x => x)
            .Must(x => !x.StartDateUtc.HasValue || !x.DueDateUtc.HasValue || x.DueDateUtc >= x.StartDateUtc)
            .WithMessage("Due date must be on or after the start date.");
    }
}

public sealed class UpdateWorkItemHandler : IRequestHandler<UpdateWorkItemCommand>
{
    private readonly IWorkItemRepository _items;
    private readonly IProjectRepositoryStore _repos;
    private readonly ISprintRepository _sprints;
    private readonly IUnitOfWork _uow;

    public UpdateWorkItemHandler(IWorkItemRepository items, IProjectRepositoryStore repos, ISprintRepository sprints, IUnitOfWork uow)
        => (_items, _repos, _sprints, _uow) = (items, repos, sprints, uow);

    public async Task Handle(UpdateWorkItemCommand cmd, CancellationToken ct)
    {
        var item = await _items.GetByIdAsync(cmd.Id, ct)
            ?? throw new KeyNotFoundException($"Work item {cmd.Id} not found.");

        var repo = await _repos.GetByIdAsync(item.RepositoryId, ct)
            ?? throw new KeyNotFoundException($"Repository {item.RepositoryId} not found.");

        ScrumAuthorization.EnsureCanAccess(repo, cmd.CurrentUserId, cmd.CurrentUserRoles);

        var type = Enum.Parse<WorkItemType>(cmd.Type, true);
        var priority = Enum.Parse<WorkItemPriority>(cmd.Priority, true);

        item.UpdateDetails(cmd.Title, cmd.Description, type, priority, cmd.StoryPoints, cmd.AssigneeUserId, cmd.BacklogId);

        WorkItemType? parentType = null;
        if (cmd.ParentId.HasValue)
        {
            var parent = await _items.GetByIdAsync(cmd.ParentId.Value, ct)
                ?? throw new KeyNotFoundException($"Parent work item {cmd.ParentId} not found.");
            if (parent.RepositoryId != item.RepositoryId)
                throw new DomainException("Parent work item must belong to the same repository.");
            parentType = parent.Type;
        }
        item.SetParent(cmd.ParentId, parentType);

        if (cmd.SprintId.HasValue)
        {
            var sprint = await _sprints.GetByIdAsync(cmd.SprintId.Value, ct)
                ?? throw new KeyNotFoundException($"Sprint {cmd.SprintId} not found.");
            if (sprint.RepositoryId != item.RepositoryId)
                throw new DomainException("Sprint must belong to the same repository.");
        }
        item.SetSprint(cmd.SprintId);
        item.SetSchedule(cmd.StartDateUtc, cmd.DueDateUtc);
        item.SetPercentComplete(cmd.PercentComplete);

        _items.Update(item);
        await _uow.SaveChangesAsync(ct);
    }
}
