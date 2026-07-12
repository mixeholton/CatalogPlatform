using Catalog.Application.Common;
using Catalog.Domain.Scrum;
using Catalog.Shared.Contracts.Scrum;
using FluentValidation;
using MediatR;

namespace Catalog.Application.Scrum.Boards.Commands;

public sealed record UpdateBoardColumnsCommand(
    Guid Id,
    IReadOnlyList<BoardColumnDto> Columns,
    Guid CurrentUserId,
    IReadOnlyCollection<string> CurrentUserRoles) : IRequest;

public sealed class UpdateBoardColumnsValidator : AbstractValidator<UpdateBoardColumnsCommand>
{
    public UpdateBoardColumnsValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Columns).NotEmpty();
        RuleForEach(x => x.Columns).ChildRules(c =>
        {
            c.RuleFor(x => x.Key).NotEmpty().MaximumLength(50);
            c.RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
            c.RuleFor(x => x.WipLimit).GreaterThanOrEqualTo(0).When(x => x.WipLimit.HasValue);
        });
    }
}

public sealed class UpdateBoardColumnsHandler : IRequestHandler<UpdateBoardColumnsCommand>
{
    private readonly IBoardRepository _boards;
    private readonly IProjectRepositoryStore _repos;
    private readonly IUnitOfWork _uow;

    public UpdateBoardColumnsHandler(IBoardRepository boards, IProjectRepositoryStore repos, IUnitOfWork uow)
        => (_boards, _repos, _uow) = (boards, repos, uow);

    public async Task Handle(UpdateBoardColumnsCommand cmd, CancellationToken ct)
    {
        var board = await _boards.GetByIdAsync(cmd.Id, ct)
            ?? throw new KeyNotFoundException($"Board {cmd.Id} not found.");

        var repo = await _repos.GetByIdAsync(board.RepositoryId, ct)
            ?? throw new KeyNotFoundException($"Repository {board.RepositoryId} not found.");

        ScrumAuthorization.EnsureCanAccess(repo, cmd.CurrentUserId, cmd.CurrentUserRoles);

        var columns = cmd.Columns
            .Select(c => new BoardColumn(c.Key, c.Name, c.Order, c.WipLimit))
            .ToList();

        board.ReplaceColumns(columns);

        _boards.Update(board);
        await _uow.SaveChangesAsync(ct);
    }
}
