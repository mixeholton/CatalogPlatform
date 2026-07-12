using Catalog.Application.Common;
using Catalog.Domain.Scrum;
using MediatR;

namespace Catalog.Application.Scrum.Repositories.Commands;

public sealed record DeleteRepositoryCommand(
    Guid Id,
    Guid CurrentUserId,
    IReadOnlyCollection<string> CurrentUserRoles) : IRequest;

public sealed class DeleteRepositoryHandler : IRequestHandler<DeleteRepositoryCommand>
{
    private readonly IProjectRepositoryStore _repos;
    private readonly IUnitOfWork _uow;

    public DeleteRepositoryHandler(IProjectRepositoryStore repos, IUnitOfWork uow)
        => (_repos, _uow) = (repos, uow);

    public async Task Handle(DeleteRepositoryCommand cmd, CancellationToken ct)
    {
        var repo = await _repos.GetByIdAsync(cmd.Id, ct);
        if (repo is null) return;

        ScrumAuthorization.EnsureCanAccess(repo, cmd.CurrentUserId, cmd.CurrentUserRoles);

        _repos.Remove(repo);
        await _uow.SaveChangesAsync(ct);
    }
}
