using Catalog.Application.Common;
using Catalog.Shared.Contracts;
using Catalog.Shared.Contracts.Scrum;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Application.Scrum.Repositories.Queries;

public sealed record GetRepositoriesQuery(
    Guid CurrentUserId,
    bool IsAdmin,
    bool AllUsers = false,
    int Page = 1,
    int PageSize = 24,
    string? Search = null,
    string? Sort = null) : IRequest<PagedResult<RepositoryDto>>;

public sealed class GetRepositoriesHandler
    : IRequestHandler<GetRepositoriesQuery, PagedResult<RepositoryDto>>
{
    private readonly IReadOnlyDbContext _db;

    public GetRepositoriesHandler(IReadOnlyDbContext db) => _db = db;

    public async Task<PagedResult<RepositoryDto>> Handle(GetRepositoriesQuery q, CancellationToken ct)
    {
        var page = Math.Max(1, q.Page);
        var size = Math.Clamp(q.PageSize, 1, 100);

        var query = _db.ScrumRepositories;

        if (!(q.IsAdmin && q.AllUsers))
            query = query.Where(x => x.OwnerUserId == q.CurrentUserId);

        if (!string.IsNullOrWhiteSpace(q.Search))
        {
            var s = q.Search.Trim();
            query = query.Where(x =>
                EF.Functions.Like(x.Name, $"%{s}%") ||
                EF.Functions.Like(x.Key, $"%{s}%"));
        }

        query = q.Sort?.ToLowerInvariant() switch
        {
            "name-desc" => query.OrderByDescending(x => x.Name),
            "created"   => query.OrderByDescending(x => x.CreatedUtc),
            "created-asc" => query.OrderBy(x => x.CreatedUtc),
            "key"       => query.OrderBy(x => x.Key),
            _           => query.OrderBy(x => x.Name)
        };

        var total = await query.CountAsync(ct);

        var items = await query
            .Skip((page - 1) * size)
            .Take(size)
            .Select(x => new RepositoryDto(
                x.Id, x.Name, x.Key, x.Description, x.OwnerUserId, x.CreatedUtc, x.UpdatedUtc,
                _db.ScrumBacklogs.Count(b => b.RepositoryId == x.Id),
                _db.ScrumBoards.Count(b => b.RepositoryId == x.Id)))
            .ToListAsync(ct);

        return new PagedResult<RepositoryDto>(items, total, page, size);
    }
}
