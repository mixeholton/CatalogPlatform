using Catalog.Application.Common;
using Catalog.Application.Scrum.WorkItems;
using Catalog.Shared.Contracts.Scrum;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Application.Scrum.WorkItems.Queries;

public sealed record GetWorkItemByIdQuery(
    Guid Id,
    Guid CurrentUserId,
    bool IsAdmin) : IRequest<WorkItemDetailDto?>;

public sealed class GetWorkItemByIdHandler
    : IRequestHandler<GetWorkItemByIdQuery, WorkItemDetailDto?>
{
    private readonly IReadOnlyDbContext _db;

    public GetWorkItemByIdHandler(IReadOnlyDbContext db) => _db = db;

    public async Task<WorkItemDetailDto?> Handle(GetWorkItemByIdQuery q, CancellationToken ct)
    {
        var item = await _db.ScrumWorkItems.FirstOrDefaultAsync(x => x.Id == q.Id, ct);
        if (item is null) return null;

        var repo = await _db.ScrumRepositories.FirstOrDefaultAsync(x => x.Id == item.RepositoryId, ct);
        if (repo is null) return null;
        if (repo.OwnerUserId != q.CurrentUserId && !q.IsAdmin) return null;

        var dto = WorkItemDtoMapper.ToDto(item);

        var parentTitle = item.ParentId.HasValue
            ? await _db.ScrumWorkItems.Where(x => x.Id == item.ParentId).Select(x => x.Title).FirstOrDefaultAsync(ct)
            : null;

        var children = await _db.ScrumWorkItems.Where(x => x.ParentId == item.Id).OrderBy(x => x.Rank)
            .Select(x => new WorkItemDto(x.Id, x.RepositoryId, x.BacklogId, x.Type.ToString(), x.Title, x.Description,
                x.Status, x.Priority.ToString(), x.StoryPoints, x.AssigneeUserId, x.Rank, x.CreatedUtc, x.UpdatedUtc, x.ParentId,
                x.PercentComplete, x.StartDateUtc, x.DueDateUtc, x.SprintId, new List<Guid>()))
            .ToListAsync(ct);

        var commitLinks = item.CommitLinks
            .OrderByDescending(c => c.AddedUtc)
            .Select(c => new CommitLinkDto(c.Id, c.Sha, c.Message, c.Url, c.Author, c.CommittedUtc, c.AddedByUserId, c.AddedUtc))
            .ToList();

        var depIds = item.Dependencies.Select(d => d.DependsOnWorkItemId).ToList();
        var depTitles = await _db.ScrumWorkItems.Where(x => depIds.Contains(x.Id))
            .Select(x => new { x.Id, x.Title, x.Status })
            .ToDictionaryAsync(x => x.Id, ct);

        var dependencies = item.Dependencies
            .Select(d => new WorkItemDependencyDto(
                d.Id,
                d.DependsOnWorkItemId,
                depTitles.TryGetValue(d.DependsOnWorkItemId, out var t) ? t.Title : "(unknown)",
                depTitles.TryGetValue(d.DependsOnWorkItemId, out var t2) ? t2.Status : ""))
            .ToList();

        return new WorkItemDetailDto(dto, parentTitle, children, commitLinks, dependencies);
    }
}
