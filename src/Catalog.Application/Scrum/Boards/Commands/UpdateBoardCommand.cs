using Catalog.Application.Common;
using Catalog.Domain.Scrum;
using FluentValidation;
using MediatR;

namespace Catalog.Application.Scrum.Boards.Commands;

public sealed record UpdateBoardCommand(
    Guid Id,
    string Name,
    string Description,
    Guid CurrentUserId,
    IReadOnlyCollection<string> CurrentUserRoles) : IRequest;

public sealed class UpdateBoardValidator : AbstractValidator<UpdateBoardCommand>
{
    public UpdateBoardValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).NotNull().MaximumLength(2000);
    }
}

public sealed class UpdateBoardHandler : IRequestHandler<UpdateBoardCommand>
{
    private readonly IBoardRepository _boards;
    private readonly IProjectRepositoryStore _repos;
    private readonly IUnitOfWork _uow;

    public UpdateBoardHandler(IBoardRepository boards, IProjectRepositoryStore repos, IUnitOfWork uow)
        => (_boards, _repos, _uow) = (boards, repos, uow);

    public async Task Handle(UpdateBoardCommand cmd, CancellationToken ct)
    {
        var board = await _boards.GetByIdAsync(cmd.Id, ct)
            ?? throw new KeyNotFoundException($"Board {cmd.Id} not found.");

        var repo = await _repos.GetByIdAsync(board.RepositoryId, ct)
            ?? throw new KeyNotFoundException($"Repository {board.RepositoryId} not found.");

        ScrumAuthorization.EnsureCanAccess(repo, cmd.CurrentUserId, cmd.CurrentUserRoles);

        board.UpdateDetails(cmd.Name, cmd.Description);

        _boards.Update(board);
        await _uow.SaveChangesAsync(ct);
    }
}
