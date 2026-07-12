using Catalog.Application.Common;
using Catalog.Shared.Contracts.Scrum;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Application.Scrum.Sprints.Queries;

public sealed record GetSprintsForRepositoryQuery(
    Guid RepositoryId,
    Guid CurrentUserId,
    bool IsAdmin) : IRequest<IReadOnlyList<SprintDto>>;

public sealed class GetSprintsForRepositoryHandler
    : IRequestHandler<GetSprintsForRepositoryQuery, IReadOnlyList<SprintDto>>
{
    private readonly IReadOnlyDbContext _db;

    public GetSprintsForRepositoryHandler(IReadOnlyDbContext db) => _db = db;

    public async Task<IReadOnlyList<SprintDto>> Handle(GetSprintsForRepositoryQuery q, CancellationToken ct)
    {
        var repo = await _db.ScrumRepositories.FirstOrDefaultAsync(x => x.Id == q.RepositoryId, ct);
        if (repo is null) return Array.Empty<SprintDto>();
        if (repo.OwnerUserId != q.CurrentUserId && !q.IsAdmin) return Array.Empty<SprintDto>();

        return await _db.ScrumSprints
            .Where(x => x.RepositoryId == q.RepositoryId)
            .OrderBy(x => x.StartDateUtc)
            .Select(x => new SprintDto(
                x.Id, x.RepositoryId, x.Name, x.Goal, x.StartDateUtc, x.EndDateUtc, x.CreatedUtc, x.UpdatedUtc))
            .ToListAsync(ct);
    }
}
