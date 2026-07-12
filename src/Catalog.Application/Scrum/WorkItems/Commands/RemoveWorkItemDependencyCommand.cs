using Catalog.Application.Common;
using Catalog.Domain.Scrum;
using MediatR;

namespace Catalog.Application.Scrum.WorkItems.Commands;

public sealed record RemoveWorkItemDependencyCommand(
    Guid WorkItemId,
    Guid DependencyId,
    Guid CurrentUserId,
    IReadOnlyCollection<string> CurrentUserRoles) : IRequest;

public sealed class RemoveWorkItemDependencyHandler : IRequestHandler<RemoveWorkItemDependencyCommand>
{
    private readonly IProjectRepositoryStore _repos;
    private readonly IWorkItemRepository _items;
    private readonly IUnitOfWork _uow;

    public RemoveWorkItemDependencyHandler(IProjectRepositoryStore repos, IWorkItemRepository items, IUnitOfWork uow)
        => (_repos, _items, _uow) = (repos, items, uow);

    public async Task Handle(RemoveWorkItemDependencyCommand cmd, CancellationToken ct)
    {
        var item = await _items.GetByIdAsync(cmd.WorkItemId, ct)
            ?? throw new KeyNotFoundException($"Work item {cmd.WorkItemId} not found.");

        var repo = await _repos.GetByIdAsync(item.RepositoryId, ct)
            ?? throw new KeyNotFoundException($"Repository {item.RepositoryId} not found.");

        ScrumAuthorization.EnsureCanAccess(repo, cmd.CurrentUserId, cmd.CurrentUserRoles);

        item.RemoveDependency(cmd.DependencyId);

        _items.Update(item);
        await _uow.SaveChangesAsync(ct);
    }
}
