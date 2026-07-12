using Catalog.Application.Common;
using Catalog.Shared.Contracts;
using Catalog.Shared.Contracts.Boardgames;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Application.Boardgames.Queries;

public sealed record GetBoardgamesQuery(
    int Page = 1,
    int PageSize = 24,
    string? Search = null,
    int? MinPlayers = null,
    int? MaxPlayTimeMinutes = null,
    int? YearFrom = null,
    int? YearTo = null,
    string? Sort = null) : IRequest<PagedResult<BoardgameDto>>;

public sealed class GetBoardgamesHandler
    : IRequestHandler<GetBoardgamesQuery, PagedResult<BoardgameDto>>
{
    private readonly IReadOnlyDbContext _db;

    public GetBoardgamesHandler(IReadOnlyDbContext db) => _db = db;

    public async Task<PagedResult<BoardgameDto>> Handle(GetBoardgamesQuery q, CancellationToken ct)
    {
        var page = Math.Max(1, q.Page);
        var size = Math.Clamp(q.PageSize, 1, 100);

        var query = _db.Boardgames;

        if (!string.IsNullOrWhiteSpace(q.Search))
        {
            var s = q.Search.Trim();
            query = query.Where(x =>
                EF.Functions.Like(x.Title, $"%{s}%") ||
                (x.Designer != null && EF.Functions.Like(x.Designer, $"%{s}%")) ||
                (x.Publisher != null && EF.Functions.Like(x.Publisher, $"%{s}%")));
        }

        if (q.MinPlayers.HasValue)
            query = query.Where(x => x.Players.Min <= q.MinPlayers && x.Players.Max >= q.MinPlayers);

        if (q.MaxPlayTimeMinutes.HasValue)
        {
            var ticks = TimeSpan.FromMinutes(q.MaxPlayTimeMinutes.Value).Ticks;
            query = query.Where(x => x.PlayTime.Ticks <= ticks);
        }

        if (q.YearFrom.HasValue)
            query = query.Where(x => x.YearPublished >= q.YearFrom);

        if (q.YearTo.HasValue)
            query = query.Where(x => x.YearPublished <= q.YearTo);

        query = q.Sort?.ToLowerInvariant() switch
        {
            "rating"     => query.OrderByDescending(x => x.Rating ?? 0).ThenBy(x => x.Title),
            "year"       => query.OrderByDescending(x => x.YearPublished ?? 0).ThenBy(x => x.Title),
            "year-asc"   => query.OrderBy(x => x.YearPublished ?? 9999).ThenBy(x => x.Title),
            "title-desc" => query.OrderByDescending(x => x.Title),
            _            => query.OrderBy(x => x.Title)
        };

        var total = await query.CountAsync(ct);

        var items = await query
            .Skip((page - 1) * size)
            .Take(size)
            .Select(x => new BoardgameDto(
                x.Id, x.Title, x.Description,
                x.Players.Min, x.Players.Max,
                (int)x.PlayTime.TotalMinutes,
                x.Price.Amount, x.Price.Currency,
                x.Designer, x.Publisher,
                x.YearPublished, x.ImageUrl, x.Rating))
            .ToListAsync(ct);

        return new PagedResult<BoardgameDto>(items, total, page, size);
    }
}
