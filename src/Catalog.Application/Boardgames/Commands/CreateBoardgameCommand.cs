using Catalog.Application.Common;
using Catalog.Domain.Boardgames;
using Catalog.Domain.Common.ValueObjects;
using FluentValidation;
using MediatR;

namespace Catalog.Application.Boardgames.Commands;

public sealed record CreateBoardgameCommand(
    string Title,
    string Description,
    int MinPlayers,
    int MaxPlayers,
    int PlayTimeMinutes,
    decimal Price,
    string Currency,
    string? Designer,
    string? Publisher) : IRequest<Guid>;

public sealed class CreateBoardgameValidator : AbstractValidator<CreateBoardgameCommand>
{
    public CreateBoardgameValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).NotNull().MaximumLength(2000);
        RuleFor(x => x.MinPlayers).GreaterThanOrEqualTo(1);
        RuleFor(x => x.MaxPlayers).GreaterThanOrEqualTo(x => x.MinPlayers);
        RuleFor(x => x.PlayTimeMinutes).GreaterThan(0);
        RuleFor(x => x.Price).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Currency).NotEmpty().Length(3);
    }
}

public sealed class CreateBoardgameHandler : IRequestHandler<CreateBoardgameCommand, Guid>
{
    private readonly IBoardgameRepository _repo;
    private readonly IUnitOfWork _uow;

    public CreateBoardgameHandler(IBoardgameRepository repo, IUnitOfWork uow)
        => (_repo, _uow) = (repo, uow);

    public async Task<Guid> Handle(CreateBoardgameCommand cmd, CancellationToken ct)
    {
        var bg = Boardgame.Create(
            cmd.Title,
            cmd.Description,
            new PlayerRange(cmd.MinPlayers, cmd.MaxPlayers),
            TimeSpan.FromMinutes(cmd.PlayTimeMinutes),
            new Money(cmd.Price, cmd.Currency),
            cmd.Designer,
            cmd.Publisher);

        await _repo.AddAsync(bg, ct);
        await _uow.SaveChangesAsync(ct);
        return bg.Id;
    }
}
