using Catalog.Application.Common;
using Catalog.Shared.Contracts;
using Catalog.Shared.Contracts.CatalogVerticalNames;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Application.CatalogVerticalNames.Queries;

public sealed record GetCatalogVerticalPluralQuery(
    int Page = 1,
    int PageSize = 24,
    string? Search = null,
    string? Genre = null,
    int? YearFrom = null,
    int? YearTo = null,
    string? Sort = null) : IRequest<PagedResult<CatalogVerticalNameDto>>;

public sealed class GetCatalogVerticalPluralHandler
    : IRequestHandler<GetCatalogVerticalPluralQuery, PagedResult<CatalogVerticalNameDto>>
{
    private readonly IReadOnlyDbContext _db;
    public GetCatalogVerticalPluralHandler(IReadOnlyDbContext db) => _db = db;

    public async Task<PagedResult<CatalogVerticalNameDto>> Handle(
        GetCatalogVerticalPluralQuery q, CancellationToken ct)
    {
        var page = Math.Max(1, q.Page);
        var size = Math.Clamp(q.PageSize, 1, 100);

        // IMPORTANT: this assumes IReadOnlyDbContext has a CatalogVerticalPlural property.
        // Add it manually — see WIRING-UP.md step 1.
        var query = _db.CatalogVerticalPlural;

        if (!string.IsNullOrWhiteSpace(q.Search))
        {
            var s = q.Search.Trim();
            query = query.Where(x => EF.Functions.Like(x.Title, $"%{s}%"));
        }

        if (!string.IsNullOrWhiteSpace(q.Genre))
            query = query.Where(x => x.Genre == q.Genre);

        if (q.YearFrom.HasValue) query = query.Where(x => x.Year >= q.YearFrom);
        if (q.YearTo.HasValue)   query = query.Where(x => x.Year <= q.YearTo);

        query = q.Sort?.ToLowerInvariant() switch
        {
            "rating"     => query.OrderByDescending(x => x.Rating ?? 0).ThenBy(x => x.Title),
            "year"       => query.OrderByDescending(x => x.Year ?? 0).ThenBy(x => x.Title),
            "year-asc"   => query.OrderBy(x => x.Year ?? 9999).ThenBy(x => x.Title),
            "title-desc" => query.OrderByDescending(x => x.Title),
            _            => query.OrderBy(x => x.Title)
        };

        var total = await query.CountAsync(ct);
        var items = await query
            .Skip((page - 1) * size).Take(size)
            .Select(x => new CatalogVerticalNameDto(
                x.Id, x.Title, x.Description, x.Genre, x.Year, x.ImageUrl, x.Rating))
            .ToListAsync(ct);

        return new PagedResult<CatalogVerticalNameDto>(items, total, page, size);
    }
}

public sealed record GetCatalogVerticalNameByIdQuery(Guid Id) : IRequest<CatalogVerticalNameDto?>;

public sealed class GetCatalogVerticalNameByIdHandler
    : IRequestHandler<GetCatalogVerticalNameByIdQuery, CatalogVerticalNameDto?>
{
    private readonly IReadOnlyDbContext _db;
    public GetCatalogVerticalNameByIdHandler(IReadOnlyDbContext db) => _db = db;

    public Task<CatalogVerticalNameDto?> Handle(GetCatalogVerticalNameByIdQuery q, CancellationToken ct)
        => _db.CatalogVerticalPlural
            .Where(x => x.Id == q.Id)
            .Select(x => new CatalogVerticalNameDto(
                x.Id, x.Title, x.Description, x.Genre, x.Year, x.ImageUrl, x.Rating))
            .FirstOrDefaultAsync(ct);
}

public sealed record GetCatalogVerticalNameGenresQuery : IRequest<IReadOnlyList<string>>;

public sealed class GetCatalogVerticalNameGenresHandler
    : IRequestHandler<GetCatalogVerticalNameGenresQuery, IReadOnlyList<string>>
{
    private readonly IReadOnlyDbContext _db;
    public GetCatalogVerticalNameGenresHandler(IReadOnlyDbContext db) => _db = db;

    public async Task<IReadOnlyList<string>> Handle(GetCatalogVerticalNameGenresQuery q, CancellationToken ct)
        => await _db.CatalogVerticalPlural
            .Where(x => x.Genre != null)
            .Select(x => x.Genre!)
            .Distinct().OrderBy(x => x).ToListAsync(ct);
}
