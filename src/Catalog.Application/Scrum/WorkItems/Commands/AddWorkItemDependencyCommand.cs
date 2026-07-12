using Catalog.Application.Common;
using Catalog.Domain.Common;
using Catalog.Domain.Scrum;
using FluentValidation;
using MediatR;

namespace Catalog.Application.Scrum.WorkItems.Commands;

public sealed record AddWorkItemDependencyCommand(
    Guid WorkItemId,
    Guid DependsOnWorkItemId,
    Guid CurrentUserId,
    IReadOnlyCollection<string> CurrentUserRoles) : IRequest<Guid>;

public sealed class AddWorkItemDependencyValidator : AbstractValidator<AddWorkItemDependencyCommand>
{
    public AddWorkItemDependencyValidator()
    {
        RuleFor(x => x.WorkItemId).NotEmpty();
        RuleFor(x => x.DependsOnWorkItemId).NotEmpty();
    }
}

public sealed class AddWorkItemDependencyHandler : IRequestHandler<AddWorkItemDependencyCommand, Guid>
{
    private readonly IProjectRepositoryStore _repos;
    private readonly IWorkItemRepository _items;
    private readonly IUnitOfWork _uow;

    public AddWorkItemDependencyHandler(IProjectRepositoryStore repos, IWorkItemRepository items, IUnitOfWork uow)
        => (_repos, _items, _uow) = (repos, items, uow);

    public async Task<Guid> Handle(AddWorkItemDependencyCommand cmd, CancellationToken ct)
    {
        var item = await _items.GetByIdAsync(cmd.WorkItemId, ct)
            ?? throw new KeyNotFoundException($"Work item {cmd.WorkItemId} not found.");

        var repo = await _repos.GetByIdAsync(item.RepositoryId, ct)
            ?? throw new KeyNotFoundException($"Repository {item.RepositoryId} not found.");

        ScrumAuthorization.EnsureCanAccess(repo, cmd.CurrentUserId, cmd.CurrentUserRoles);

        var dependsOn = await _items.GetByIdAsync(cmd.DependsOnWorkItemId, ct)
            ?? throw new KeyNotFoundException($"Work item {cmd.DependsOnWorkItemId} not found.");

        if (dependsOn.RepositoryId != item.RepositoryId)
            throw new DomainException("Dependency must be in the same repository.");

        var graph = await _items.GetDependencyGraphAsync(item.RepositoryId, ct);
        if (CreatesCycle(graph, cmd.DependsOnWorkItemId, cmd.WorkItemId))
            throw new DomainException("This dependency would create a cycle.");

        var depId = item.AddDependency(cmd.DependsOnWorkItemId, cmd.CurrentUserId);

        _items.Update(item);
        await _uow.SaveChangesAsync(ct);
        return depId;
    }

    private static bool CreatesCycle(IReadOnlyDictionary<Guid, IReadOnlyList<Guid>> graph, Guid from, Guid target)
    {
        var visited = new HashSet<Guid>();
        var queue = new Queue<Guid>();
        queue.Enqueue(from);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            if (current == target) return true;
            if (!visited.Add(current)) continue;

            if (graph.TryGetValue(current, out var deps))
            {
                foreach (var dep in deps)
                    queue.Enqueue(dep);
            }
        }

        return false;
    }
}
