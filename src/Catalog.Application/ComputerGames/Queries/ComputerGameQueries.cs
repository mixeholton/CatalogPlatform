using Catalog.Application.Common;
using Catalog.Shared.Contracts;
using Catalog.Shared.Contracts.ComputerGames;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Application.ComputerGames.Queries;

public sealed record GetComputerGamesQuery(
    int Page = 1,
    int PageSize = 24,
    string? Search = null,
    string? Genre = null,
    string? Platform = null,
    int? YearFrom = null,
    int? YearTo = null,
    string? Sort = null) : IRequest<PagedResult<ComputerGameDto>>;

public sealed class GetComputerGamesHandler : IRequestHandler<GetComputerGamesQuery, PagedResult<ComputerGameDto>>
{
    private readonly IReadOnlyDbContext _db;
    public GetComputerGamesHandler(IReadOnlyDbContext db) => _db = db;

    public async Task<PagedResult<ComputerGameDto>> Handle(GetComputerGamesQuery q, CancellationToken ct)
    {
        var page = Math.Max(1, q.Page);
        var size = Math.Clamp(q.PageSize, 1, 100);

        var query = _db.ComputerGames;

        if (!string.IsNullOrWhiteSpace(q.Search))
        {
            var s = q.Search.Trim();
            query = query.Where(x =>
                EF.Functions.Like(x.Title, $"%{s}%") ||
                EF.Functions.Like(x.Studio, $"%{s}%"));
        }

        if (!string.IsNullOrWhiteSpace(q.Genre))
            query = query.Where(x => x.Genre == q.Genre);

        if (!string.IsNullOrWhiteSpace(q.Platform))
            query = query.Where(x => x.Platform == q.Platform);

        if (q.YearFrom.HasValue) query = query.Where(x => x.ReleaseYear >= q.YearFrom);
        if (q.YearTo.HasValue) query = query.Where(x => x.ReleaseYear <= q.YearTo);

        query = q.Sort?.ToLowerInvariant() switch
        {
            "rating"     => query.OrderByDescending(x => x.Rating ?? 0).ThenBy(x => x.Title),
            "year"       => query.OrderByDescending(x => x.ReleaseYear).ThenBy(x => x.Title),
            "year-asc"   => query.OrderBy(x => x.ReleaseYear).ThenBy(x => x.Title),
            "title-desc" => query.OrderByDescending(x => x.Title),
            _            => query.OrderBy(x => x.Title)
        };

        var total = await query.CountAsync(ct);

        var items = await query
            .Skip((page - 1) * size).Take(size)
            .Select(x => new ComputerGameDto(
                x.Id, x.Title, x.Studio, x.Platform, x.ReleaseYear,
                x.Genre, x.Description, x.ImageUrl, x.Rating))
            .ToListAsync(ct);

        return new PagedResult<ComputerGameDto>(items, total, page, size);
    }
}

public sealed record GetComputerGameByIdQuery(Guid Id) : IRequest<ComputerGameDto?>;

public sealed class GetComputerGameByIdHandler : IRequestHandler<GetComputerGameByIdQuery, ComputerGameDto?>
{
    private readonly IReadOnlyDbContext _db;
    public GetComputerGameByIdHandler(IReadOnlyDbContext db) => _db = db;

    public Task<ComputerGameDto?> Handle(GetComputerGameByIdQuery q, CancellationToken ct)
        => _db.ComputerGames
            .Where(x => x.Id == q.Id)
            .Select(x => new ComputerGameDto(
                x.Id, x.Title, x.Studio, x.Platform, x.ReleaseYear,
                x.Genre, x.Description, x.ImageUrl, x.Rating))
            .FirstOrDefaultAsync(ct);
}

public sealed record GetComputerGameFacetsQuery : IRequest<ComputerGameFacets>;

public sealed record ComputerGameFacets(IReadOnlyList<string> Genres, IReadOnlyList<string> Platforms);

public sealed class GetComputerGameFacetsHandler : IRequestHandler<GetComputerGameFacetsQuery, ComputerGameFacets>
{
    private readonly IReadOnlyDbContext _db;
    public GetComputerGameFacetsHandler(IReadOnlyDbContext db) => _db = db;

    public async Task<ComputerGameFacets> Handle(GetComputerGameFacetsQuery q, CancellationToken ct)
    {
        var genres = await _db.ComputerGames
            .Where(x => x.Genre != null)
            .Select(x => x.Genre!).Distinct().OrderBy(x => x).ToListAsync(ct);

        var platforms = await _db.ComputerGames
            .Select(x => x.Platform).Distinct().OrderBy(x => x).ToListAsync(ct);

        return new ComputerGameFacets(genres, platforms);
    }
}
