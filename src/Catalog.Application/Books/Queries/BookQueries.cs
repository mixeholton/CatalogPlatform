using Catalog.Application.Common;
using Catalog.Shared.Contracts;
using Catalog.Shared.Contracts.Books;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Application.Books.Queries;

public sealed record GetBooksQuery(
    int Page = 1,
    int PageSize = 24,
    string? Search = null,
    string? Genre = null,
    int? YearFrom = null,
    int? YearTo = null,
    string? Sort = null) : IRequest<PagedResult<BookDto>>;

public sealed class GetBooksHandler : IRequestHandler<GetBooksQuery, PagedResult<BookDto>>
{
    private readonly IReadOnlyDbContext _db;
    public GetBooksHandler(IReadOnlyDbContext db) => _db = db;

    public async Task<PagedResult<BookDto>> Handle(GetBooksQuery q, CancellationToken ct)
    {
        var page = Math.Max(1, q.Page);
        var size = Math.Clamp(q.PageSize, 1, 100);

        var query = _db.Books;

        if (!string.IsNullOrWhiteSpace(q.Search))
        {
            var s = q.Search.Trim();
            query = query.Where(x =>
                EF.Functions.Like(x.Title, $"%{s}%") ||
                EF.Functions.Like(x.Author, $"%{s}%"));
        }

        if (!string.IsNullOrWhiteSpace(q.Genre))
            query = query.Where(x => x.Genre == q.Genre);

        if (q.YearFrom.HasValue) query = query.Where(x => x.PublishedYear >= q.YearFrom);
        if (q.YearTo.HasValue) query = query.Where(x => x.PublishedYear <= q.YearTo);

        query = q.Sort?.ToLowerInvariant() switch
        {
            "rating"     => query.OrderByDescending(x => x.Rating ?? 0).ThenBy(x => x.Title),
            "year"       => query.OrderByDescending(x => x.PublishedYear ?? 0).ThenBy(x => x.Title),
            "year-asc"   => query.OrderBy(x => x.PublishedYear ?? 9999).ThenBy(x => x.Title),
            "title-desc" => query.OrderByDescending(x => x.Title),
            _            => query.OrderBy(x => x.Title)
        };

        var total = await query.CountAsync(ct);

        var items = await query
            .Skip((page - 1) * size).Take(size)
            .Select(x => new BookDto(
                x.Id, x.Title, x.Author, x.Genre, x.Isbn,
                x.PublishedYear, x.Pages, x.Description,
                x.ImageUrl, x.Rating))
            .ToListAsync(ct);

        return new PagedResult<BookDto>(items, total, page, size);
    }
}

public sealed record GetBookByIdQuery(Guid Id) : IRequest<BookDto?>;

public sealed class GetBookByIdHandler : IRequestHandler<GetBookByIdQuery, BookDto?>
{
    private readonly IReadOnlyDbContext _db;
    public GetBookByIdHandler(IReadOnlyDbContext db) => _db = db;

    public Task<BookDto?> Handle(GetBookByIdQuery q, CancellationToken ct)
        => _db.Books
            .Where(x => x.Id == q.Id)
            .Select(x => new BookDto(
                x.Id, x.Title, x.Author, x.Genre, x.Isbn,
                x.PublishedYear, x.Pages, x.Description,
                x.ImageUrl, x.Rating))
            .FirstOrDefaultAsync(ct);
}

public sealed record GetBookGenresQuery : IRequest<IReadOnlyList<string>>;

public sealed class GetBookGenresHandler : IRequestHandler<GetBookGenresQuery, IReadOnlyList<string>>
{
    private readonly IReadOnlyDbContext _db;
    public GetBookGenresHandler(IReadOnlyDbContext db) => _db = db;

    public async Task<IReadOnlyList<string>> Handle(GetBookGenresQuery q, CancellationToken ct) =>
        await _db.Books.Select(x => x.Genre).Distinct().OrderBy(x => x).ToListAsync(ct);
}
