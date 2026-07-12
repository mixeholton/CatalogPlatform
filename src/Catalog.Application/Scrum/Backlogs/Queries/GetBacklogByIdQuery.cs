using Catalog.Application.Common;
using Catalog.Shared.Contracts.Scrum;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Application.Scrum.Backlogs.Queries;

public sealed record GetBacklogByIdQuery(
    Guid Id,
    Guid CurrentUserId,
    bool IsAdmin) : IRequest<BacklogDto?>;

public sealed class GetBacklogByIdHandler
    : IRequestHandler<GetBacklogByIdQuery, BacklogDto?>
{
    private readonly IReadOnlyDbContext _db;

    public GetBacklogByIdHandler(IReadOnlyDbContext db) => _db = db;

    public async Task<BacklogDto?> Handle(GetBacklogByIdQuery q, CancellationToken ct)
    {
        var backlog = await _db.ScrumBacklogs.FirstOrDefaultAsync(x => x.Id == q.Id, ct);
        if (backlog is null) return null;

        var repo = await _db.ScrumRepositories.FirstOrDefaultAsync(x => x.Id == backlog.RepositoryId, ct);
        if (repo is null) return null;
        if (repo.OwnerUserId != q.CurrentUserId && !q.IsAdmin) return null;

        var itemCount = await _db.ScrumWorkItems.CountAsync(w => w.BacklogId == backlog.Id, ct);

        return new BacklogDto(backlog.Id, backlog.RepositoryId, backlog.Name, backlog.Description, backlog.CreatedUtc, itemCount);
    }
}
