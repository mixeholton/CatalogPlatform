using Catalog.Application.Common;
using Catalog.Shared.Contracts.Scrum;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Application.Scrum.Backlogs.Queries;

public sealed record GetBacklogsForRepositoryQuery(
    Guid RepositoryId,
    Guid CurrentUserId,
    bool IsAdmin) : IRequest<IReadOnlyList<BacklogDto>>;

public sealed class GetBacklogsForRepositoryHandler
    : IRequestHandler<GetBacklogsForRepositoryQuery, IReadOnlyList<BacklogDto>>
{
    private readonly IReadOnlyDbContext _db;

    public GetBacklogsForRepositoryHandler(IReadOnlyDbContext db) => _db = db;

    public async Task<IReadOnlyList<BacklogDto>> Handle(GetBacklogsForRepositoryQuery q, CancellationToken ct)
    {
        var repo = await _db.ScrumRepositories.FirstOrDefaultAsync(x => x.Id == q.RepositoryId, ct);
        if (repo is null) return Array.Empty<BacklogDto>();
        if (repo.OwnerUserId != q.CurrentUserId && !q.IsAdmin) return Array.Empty<BacklogDto>();

        return await _db.ScrumBacklogs
            .Where(x => x.RepositoryId == q.RepositoryId)
            .OrderBy(x => x.Name)
            .Select(x => new BacklogDto(
                x.Id, x.RepositoryId, x.Name, x.Description, x.CreatedUtc,
                _db.ScrumWorkItems.Count(w => w.BacklogId == x.Id)))
            .ToListAsync(ct);
    }
}
