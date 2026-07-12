using Catalog.Application.Common;
using Catalog.Domain.Scrum;
using Catalog.Shared.Contracts.Scrum;
using FluentValidation;
using MediatR;

namespace Catalog.Application.Scrum.Boards.Commands;

public sealed record CreateBoardCommand(
    Guid RepositoryId,
    string Name,
    string Description,
    IReadOnlyList<BoardColumnDto> Columns,
    Guid CurrentUserId,
    IReadOnlyCollection<string> CurrentUserRoles) : IRequest<Guid>;

public sealed class CreateBoardValidator : AbstractValidator<CreateBoardCommand>
{
    public CreateBoardValidator()
    {
        RuleFor(x => x.RepositoryId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).NotNull().MaximumLength(2000);
        RuleFor(x => x.Columns).NotEmpty();
        RuleForEach(x => x.Columns).ChildRules(c =>
        {
            c.RuleFor(x => x.Key).NotEmpty().MaximumLength(50);
            c.RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
            c.RuleFor(x => x.WipLimit).GreaterThanOrEqualTo(0).When(x => x.WipLimit.HasValue);
        });
    }
}

public sealed class CreateBoardHandler : IRequestHandler<CreateBoardCommand, Guid>
{
    private readonly IProjectRepositoryStore _repos;
    private readonly IBoardRepository _boards;
    private readonly IUnitOfWork _uow;

    public CreateBoardHandler(IProjectRepositoryStore repos, IBoardRepository boards, IUnitOfWork uow)
        => (_repos, _boards, _uow) = (repos, boards, uow);

    public async Task<Guid> Handle(CreateBoardCommand cmd, CancellationToken ct)
    {
        var repo = await _repos.GetByIdAsync(cmd.RepositoryId, ct)
            ?? throw new KeyNotFoundException($"Repository {cmd.RepositoryId} not found.");

        ScrumAuthorization.EnsureCanAccess(repo, cmd.CurrentUserId, cmd.CurrentUserRoles);

        var columns = cmd.Columns
            .Select(c => new BoardColumn(c.Key, c.Name, c.Order, c.WipLimit))
            .ToList();

        var board = Board.Create(repo.Id, cmd.Name, cmd.Description, columns);

        await _boards.AddAsync(board, ct);
        await _uow.SaveChangesAsync(ct);
        return board.Id;
    }
}
