using Catalog.Application.Common;
using Catalog.Domain.Scrum;
using MediatR;

namespace Catalog.Application.Scrum.WorkItems.Commands;

public sealed record DeleteWorkItemCommand(
    Guid Id,
    Guid CurrentUserId,
    IReadOnlyCollection<string> CurrentUserRoles) : IRequest;

public sealed class DeleteWorkItemHandler : IRequestHandler<DeleteWorkItemCommand>
{
    private readonly IWorkItemRepository _items;
    private readonly IProjectRepositoryStore _repos;
    private readonly IUnitOfWork _uow;

    public DeleteWorkItemHandler(IWorkItemRepository items, IProjectRepositoryStore repos, IUnitOfWork uow)
        => (_items, _repos, _uow) = (items, repos, uow);

    public async Task Handle(DeleteWorkItemCommand cmd, CancellationToken ct)
    {
        var item = await _items.GetByIdAsync(cmd.Id, ct);
        if (item is null) return;

        var repo = await _repos.GetByIdAsync(item.RepositoryId, ct)
            ?? throw new KeyNotFoundException($"Repository {item.RepositoryId} not found.");

        ScrumAuthorization.EnsureCanAccess(repo, cmd.CurrentUserId, cmd.CurrentUserRoles);

        _items.Remove(item);
        await _uow.SaveChangesAsync(ct);
    }
}
