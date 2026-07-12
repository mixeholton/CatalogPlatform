using Catalog.Application.Common;
using Catalog.Domain.Scrum;
using MediatR;

namespace Catalog.Application.Scrum.Backlogs.Commands;

public sealed record DeleteBacklogCommand(
    Guid Id,
    Guid CurrentUserId,
    IReadOnlyCollection<string> CurrentUserRoles) : IRequest;

public sealed class DeleteBacklogHandler : IRequestHandler<DeleteBacklogCommand>
{
    private readonly IBacklogRepository _backlogs;
    private readonly IProjectRepositoryStore _repos;
    private readonly IUnitOfWork _uow;

    public DeleteBacklogHandler(IBacklogRepository backlogs, IProjectRepositoryStore repos, IUnitOfWork uow)
        => (_backlogs, _repos, _uow) = (backlogs, repos, uow);

    public async Task Handle(DeleteBacklogCommand cmd, CancellationToken ct)
    {
        var backlog = await _backlogs.GetByIdAsync(cmd.Id, ct);
        if (backlog is null) return;

        var repo = await _repos.GetByIdAsync(backlog.RepositoryId, ct)
            ?? throw new KeyNotFoundException($"Repository {backlog.RepositoryId} not found.");

        ScrumAuthorization.EnsureCanAccess(repo, cmd.CurrentUserId, cmd.CurrentUserRoles);

        _backlogs.Remove(backlog);
        await _uow.SaveChangesAsync(ct);
    }
}
