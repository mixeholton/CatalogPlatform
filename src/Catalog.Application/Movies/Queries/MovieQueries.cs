using Catalog.Application.Common;
using Catalog.Shared.Contracts;
using Catalog.Shared.Contracts.Movies;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Application.Movies.Queries;

public sealed record GetMoviesQuery(
    int Page = 1,
    int PageSize = 24,
    string? Search = null,
    string? Genre = null,
    int? YearFrom = null,
    int? YearTo = null,
    string? Sort = null) : IRequest<PagedResult<MovieDto>>;

public sealed class GetMoviesHandler : IRequestHandler<GetMoviesQuery, PagedResult<MovieDto>>
{
    private readonly IReadOnlyDbContext _db;
    public GetMoviesHandler(IReadOnlyDbContext db) => _db = db;

    public async Task<PagedResult<MovieDto>> Handle(GetMoviesQuery q, CancellationToken ct)
    {
        var page = Math.Max(1, q.Page);
        var size = Math.Clamp(q.PageSize, 1, 100);

        var query = _db.Movies;

        if (!string.IsNullOrWhiteSpace(q.Search))
        {
            var s = q.Search.Trim();
            query = query.Where(x =>
                EF.Functions.Like(x.Title, $"%{s}%") ||
                EF.Functions.Like(x.Director, $"%{s}%"));
        }

        if (!string.IsNullOrWhiteSpace(q.Genre))
            query = query.Where(x => x.Genre == q.Genre);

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
            .Select(x => new MovieDto(
                x.Id, x.Title, x.Director, x.ReleaseYear,
                (int)x.Runtime.TotalMinutes, x.Genre,
                x.Description, x.ImageUrl, x.Rating))
            .ToListAsync(ct);

        return new PagedResult<MovieDto>(items, total, page, size);
    }
}

public sealed record GetMovieByIdQuery(Guid Id) : IRequest<MovieDto?>;

public sealed class GetMovieByIdHandler : IRequestHandler<GetMovieByIdQuery, MovieDto?>
{
    private readonly IReadOnlyDbContext _db;
    public GetMovieByIdHandler(IReadOnlyDbContext db) => _db = db;

    public Task<MovieDto?> Handle(GetMovieByIdQuery q, CancellationToken ct)
        => _db.Movies
            .Where(x => x.Id == q.Id)
            .Select(x => new MovieDto(
                x.Id, x.Title, x.Director, x.ReleaseYear,
                (int)x.Runtime.TotalMinutes, x.Genre,
                x.Description, x.ImageUrl, x.Rating))
            .FirstOrDefaultAsync(ct);
}

public sealed record GetMovieGenresQuery : IRequest<IReadOnlyList<string>>;

public sealed class GetMovieGenresHandler : IRequestHandler<GetMovieGenresQuery, IReadOnlyList<string>>
{
    private readonly IReadOnlyDbContext _db;
    public GetMovieGenresHandler(IReadOnlyDbContext db) => _db = db;

    public async Task<IReadOnlyList<string>> Handle(GetMovieGenresQuery q, CancellationToken ct) =>
        await _db.Movies.Select(x => x.Genre).Distinct().OrderBy(x => x).ToListAsync(ct);
}
