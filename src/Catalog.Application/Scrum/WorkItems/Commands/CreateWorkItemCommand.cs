using Catalog.Application.Common;
using Catalog.Domain.Common;
using Catalog.Domain.Scrum;
using FluentValidation;
using MediatR;

namespace Catalog.Application.Scrum.WorkItems.Commands;

public sealed record CreateWorkItemCommand(
    Guid RepositoryId,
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
    int PercentComplete,
    Guid CurrentUserId,
    IReadOnlyCollection<string> CurrentUserRoles) : IRequest<Guid>;

public sealed class CreateWorkItemValidator : AbstractValidator<CreateWorkItemCommand>
{
    public CreateWorkItemValidator()
    {
        RuleFor(x => x.RepositoryId).NotEmpty();
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).NotNull().MaximumLength(4000);
        RuleFor(x => x.Status).NotEmpty().MaximumLength(50);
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

public sealed class CreateWorkItemHandler : IRequestHandler<CreateWorkItemCommand, Guid>
{
    private readonly IProjectRepositoryStore _repos;
    private readonly IWorkItemRepository _items;
    private readonly ISprintRepository _sprints;
    private readonly IUnitOfWork _uow;

    public CreateWorkItemHandler(IProjectRepositoryStore repos, IWorkItemRepository items, ISprintRepository sprints, IUnitOfWork uow)
        => (_repos, _items, _sprints, _uow) = (repos, items, sprints, uow);

    public async Task<Guid> Handle(CreateWorkItemCommand cmd, CancellationToken ct)
    {
        var repo = await _repos.GetByIdAsync(cmd.RepositoryId, ct)
            ?? throw new KeyNotFoundException($"Repository {cmd.RepositoryId} not found.");

        ScrumAuthorization.EnsureCanAccess(repo, cmd.CurrentUserId, cmd.CurrentUserRoles);

        var type = Enum.Parse<WorkItemType>(cmd.Type, true);
        var priority = Enum.Parse<WorkItemPriority>(cmd.Priority, true);

        var rank = await _items.GetMaxRankAsync(cmd.RepositoryId, cmd.Status, ct) + 1;

        if (cmd.SprintId.HasValue)
        {
            var sprint = await _sprints.GetByIdAsync(cmd.SprintId.Value, ct)
                ?? throw new KeyNotFoundException($"Sprint {cmd.SprintId} not found.");
            if (sprint.RepositoryId != repo.Id)
                throw new DomainException("Sprint must belong to the same repository.");
        }

        var item = WorkItem.Create(
            repo.Id, cmd.BacklogId, type, cmd.Title, cmd.Description, cmd.Status, priority,
            cmd.StoryPoints, cmd.AssigneeUserId, rank,
            cmd.PercentComplete, cmd.StartDateUtc, cmd.DueDateUtc, cmd.SprintId);

        WorkItemType? parentType = null;
        if (cmd.ParentId.HasValue)
        {
            var parent = await _items.GetByIdAsync(cmd.ParentId.Value, ct)
                ?? throw new KeyNotFoundException($"Parent work item {cmd.ParentId} not found.");
            if (parent.RepositoryId != cmd.RepositoryId)
                throw new DomainException("Parent work item must belong to the same repository.");
            parentType = parent.Type;
        }
        item.SetParent(cmd.ParentId, parentType);

        await _items.AddAsync(item, ct);
        await _uow.SaveChangesAsync(ct);
        return item.Id;
    }
}
