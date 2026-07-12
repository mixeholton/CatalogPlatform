using Catalog.Application.Common;
using Catalog.Domain.Scrum;
using MediatR;

namespace Catalog.Application.Scrum.Boards.Commands;

public sealed record DeleteBoardCommand(
    Guid Id,
    Guid CurrentUserId,
    IReadOnlyCollection<string> CurrentUserRoles) : IRequest;

public sealed class DeleteBoardHandler : IRequestHandler<DeleteBoardCommand>
{
    private readonly IBoardRepository _boards;
    private readonly IProjectRepositoryStore _repos;
    private readonly IUnitOfWork _uow;

    public DeleteBoardHandler(IBoardRepository boards, IProjectRepositoryStore repos, IUnitOfWork uow)
        => (_boards, _repos, _uow) = (boards, repos, uow);

    public async Task Handle(DeleteBoardCommand cmd, CancellationToken ct)
    {
        var board = await _boards.GetByIdAsync(cmd.Id, ct);
        if (board is null) return;

        var repo = await _repos.GetByIdAsync(board.RepositoryId, ct)
            ?? throw new KeyNotFoundException($"Repository {board.RepositoryId} not found.");

        ScrumAuthorization.EnsureCanAccess(repo, cmd.CurrentUserId, cmd.CurrentUserRoles);

        _boards.Remove(board);
        await _uow.SaveChangesAsync(ct);
    }
}
