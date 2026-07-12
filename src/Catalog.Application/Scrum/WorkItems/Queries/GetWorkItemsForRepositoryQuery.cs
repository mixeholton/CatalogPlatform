using Catalog.Application.Common;
using Catalog.Application.Scrum.WorkItems;
using Catalog.Domain.Scrum;
using Catalog.Shared.Contracts;
using Catalog.Shared.Contracts.Scrum;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Application.Scrum.WorkItems.Queries;

public sealed record GetWorkItemsForRepositoryQuery(
    Guid RepositoryId,
    Guid CurrentUserId,
    bool IsAdmin,
    int Page = 1,
    int PageSize = 50,
    string? Search = null,
    string? Type = null,
    string? Status = null,
    string? Priority = null,
    Guid? AssigneeUserId = null,
    bool? Unassigned = null,
    Guid? BacklogId = null,
    bool? NoBacklog = null,
    string? Sort = null) : IRequest<PagedResult<WorkItemDto>>;

public sealed class GetWorkItemsForRepositoryHandler
    : IRequestHandler<GetWorkItemsForRepositoryQuery, PagedResult<WorkItemDto>>
{
    private readonly IReadOnlyDbContext _db;

    public GetWorkItemsForRepositoryHandler(IReadOnlyDbContext db) => _db = db;

    public async Task<PagedResult<WorkItemDto>> Handle(GetWorkItemsForRepositoryQuery q, CancellationToken ct)
    {
        var page = Math.Max(1, q.Page);
        var size = Math.Clamp(q.PageSize, 1, 200);

        var repo = await _db.ScrumRepositories.FirstOrDefaultAsync(x => x.Id == q.RepositoryId, ct);
        if (repo is null) return PagedResult<WorkItemDto>.Empty(page, size);
        if (repo.OwnerUserId != q.CurrentUserId && !q.IsAdmin) return PagedResult<WorkItemDto>.Empty(page, size);

        var query = _db.ScrumWorkItems.Where(x => x.RepositoryId == q.RepositoryId);

        if (!string.IsNullOrWhiteSpace(q.Search))
        {
            var s = q.Search.Trim();
            query = query.Where(x => EF.Functions.Like(x.Title, $"%{s}%"));
        }

        if (!string.IsNullOrWhiteSpace(q.Type) && Enum.TryParse<WorkItemType>(q.Type, true, out var type))
            query = query.Where(x => x.Type == type);

        if (!string.IsNullOrWhiteSpace(q.Status))
            query = query.Where(x => x.Status == q.Status);

        if (!string.IsNullOrWhiteSpace(q.Priority) && Enum.TryParse<WorkItemPriority>(q.Priority, true, out var priority))
            query = query.Where(x => x.Priority == priority);

        if (q.Unassigned == true)
            query = query.Where(x => x.AssigneeUserId == null);
        else if (q.AssigneeUserId.HasValue)
            query = query.Where(x => x.AssigneeUserId == q.AssigneeUserId);

        if (q.NoBacklog == true)
            query = query.Where(x => x.BacklogId == null);
        else if (q.BacklogId.HasValue)
            query = query.Where(x => x.BacklogId == q.BacklogId);

        query = q.Sort?.ToLowerInvariant() switch
        {
            "rank-desc"     => query.OrderByDescending(x => x.Rank),
            "priority"      => query.OrderByDescending(WorkItemSorting.PriorityRank),
            "priority-desc" => query.OrderBy(WorkItemSorting.PriorityRank),
            "title"         => query.OrderBy(x => x.Title),
            "title-desc"    => query.OrderByDescending(x => x.Title),
            "points"        => query.OrderBy(x => x.StoryPoints),
            "points-desc"   => query.OrderByDescending(x => x.StoryPoints),
            "created"       => query.OrderByDescending(x => x.CreatedUtc),
            "created-asc"   => query.OrderBy(x => x.CreatedUtc),
            _               => query.OrderBy(x => x.Rank)
        };

        var total = await query.CountAsync(ct);

        var entities = await query
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync(ct);

        var items = entities.Select(WorkItemDtoMapper.ToDto).ToList();

        return new PagedResult<WorkItemDto>(items, total, page, size);
    }
}
