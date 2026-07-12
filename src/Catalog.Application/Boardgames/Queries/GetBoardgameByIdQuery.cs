using Catalog.Application.Common;
using Catalog.Shared.Contracts.Boardgames;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Application.Boardgames.Queries;

public sealed record GetBoardgameByIdQuery(Guid Id) : IRequest<BoardgameDto?>;

public sealed class GetBoardgameByIdHandler
    : IRequestHandler<GetBoardgameByIdQuery, BoardgameDto?>
{
    private readonly IReadOnlyDbContext _db;

    public GetBoardgameByIdHandler(IReadOnlyDbContext db) => _db = db;

    public async Task<BoardgameDto?> Handle(GetBoardgameByIdQuery q, CancellationToken ct)
    {
        return await _db.Boardgames
            .Where(x => x.Id == q.Id)
            .Select(x => new BoardgameDto(
                x.Id, x.Title, x.Description,
                x.Players.Min, x.Players.Max,
                (int)x.PlayTime.TotalMinutes,
                x.Price.Amount, x.Price.Currency,
                x.Designer, x.Publisher,
                x.YearPublished, x.ImageUrl, x.Rating))
            .FirstOrDefaultAsync(ct);
    }
}
