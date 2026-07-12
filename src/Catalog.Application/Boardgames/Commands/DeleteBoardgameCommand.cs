using Catalog.Application.Common;
using Catalog.Domain.Boardgames;
using MediatR;

namespace Catalog.Application.Boardgames.Commands;

public sealed record DeleteBoardgameCommand(Guid Id) : IRequest;

public sealed class DeleteBoardgameHandler : IRequestHandler<DeleteBoardgameCommand>
{
    private readonly IBoardgameRepository _repo;
    private readonly IUnitOfWork _uow;

    public DeleteBoardgameHandler(IBoardgameRepository repo, IUnitOfWork uow)
        => (_repo, _uow) = (repo, uow);

    public async Task Handle(DeleteBoardgameCommand cmd, CancellationToken ct)
    {
        var bg = await _repo.GetByIdAsync(cmd.Id, ct);
        if (bg is null) return;

        _repo.Remove(bg);
        await _uow.SaveChangesAsync(ct);
    }
}
