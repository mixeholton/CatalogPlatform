using Catalog.Application.Common;
using Catalog.Domain.Scrum;
using MediatR;

namespace Catalog.Application.Scrum.Sprints.Commands;

public sealed record DeleteSprintCommand(
    Guid Id,
    Guid CurrentUserId,
    IReadOnlyCollection<string> CurrentUserRoles) : IRequest;

public sealed class DeleteSprintHandler : IRequestHandler<DeleteSprintCommand>
{
    private readonly ISprintRepository _sprints;
    private readonly IProjectRepositoryStore _repos;
    private readonly IUnitOfWork _uow;

    public DeleteSprintHandler(ISprintRepository sprints, IProjectRepositoryStore repos, IUnitOfWork uow)
        => (_sprints, _repos, _uow) = (sprints, repos, uow);

    public async Task Handle(DeleteSprintCommand cmd, CancellationToken ct)
    {
        var sprint = await _sprints.GetByIdAsync(cmd.Id, ct);
        if (sprint is null) return;

        var repo = await _repos.GetByIdAsync(sprint.RepositoryId, ct)
            ?? throw new KeyNotFoundException($"Repository {sprint.RepositoryId} not found.");

        ScrumAuthorization.EnsureCanAccess(repo, cmd.CurrentUserId, cmd.CurrentUserRoles);

        _sprints.Remove(sprint);
        await _uow.SaveChangesAsync(ct);
    }
}
