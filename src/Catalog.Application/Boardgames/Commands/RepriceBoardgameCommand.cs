using Catalog.Application.Common;
using Catalog.Domain.Boardgames;
using Catalog.Domain.Common.ValueObjects;
using FluentValidation;
using MediatR;

namespace Catalog.Application.Boardgames.Commands;

public sealed record RepriceBoardgameCommand(Guid Id, decimal Price, string Currency) : IRequest;

public sealed class RepriceBoardgameValidator : AbstractValidator<RepriceBoardgameCommand>
{
    public RepriceBoardgameValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Price).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Currency).NotEmpty().Length(3);
    }
}

public sealed class RepriceBoardgameHandler : IRequestHandler<RepriceBoardgameCommand>
{
    private readonly IBoardgameRepository _repo;
    private readonly IUnitOfWork _uow;

    public RepriceBoardgameHandler(IBoardgameRepository repo, IUnitOfWork uow)
        => (_repo, _uow) = (repo, uow);

    public async Task Handle(RepriceBoardgameCommand cmd, CancellationToken ct)
    {
        var bg = await _repo.GetByIdAsync(cmd.Id, ct)
            ?? throw new KeyNotFoundException($"Boardgame {cmd.Id} not found.");

        bg.Reprice(new Money(cmd.Price, cmd.Currency));
        _repo.Update(bg);
        await _uow.SaveChangesAsync(ct);
    }
}
