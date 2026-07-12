using Catalog.Application.Common;
using Catalog.Domain.Boardgames;
using Catalog.Domain.Common.ValueObjects;
using FluentValidation;
using MediatR;

namespace Catalog.Application.Boardgames.Commands;

public sealed record UpdateBoardgameCommand(
    Guid Id,
    string Title,
    string Description,
    int MinPlayers,
    int MaxPlayers,
    int PlayTimeMinutes,
    string? Designer,
    string? Publisher) : IRequest;

public sealed class UpdateBoardgameValidator : AbstractValidator<UpdateBoardgameCommand>
{
    public UpdateBoardgameValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).NotNull().MaximumLength(2000);
        RuleFor(x => x.MinPlayers).GreaterThanOrEqualTo(1);
        RuleFor(x => x.MaxPlayers).GreaterThanOrEqualTo(x => x.MinPlayers);
        RuleFor(x => x.PlayTimeMinutes).GreaterThan(0);
    }
}

public sealed class UpdateBoardgameHandler : IRequestHandler<UpdateBoardgameCommand>
{
    private readonly IBoardgameRepository _repo;
    private readonly IUnitOfWork _uow;

    public UpdateBoardgameHandler(IBoardgameRepository repo, IUnitOfWork uow)
        => (_repo, _uow) = (repo, uow);

    public async Task Handle(UpdateBoardgameCommand cmd, CancellationToken ct)
    {
        var bg = await _repo.GetByIdAsync(cmd.Id, ct)
            ?? throw new KeyNotFoundException($"Boardgame {cmd.Id} not found.");

        bg.UpdateDetails(
            cmd.Title,
            cmd.Description,
            new PlayerRange(cmd.MinPlayers, cmd.MaxPlayers),
            TimeSpan.FromMinutes(cmd.PlayTimeMinutes),
            cmd.Designer,
            cmd.Publisher);

        _repo.Update(bg);
        await _uow.SaveChangesAsync(ct);
    }
}
