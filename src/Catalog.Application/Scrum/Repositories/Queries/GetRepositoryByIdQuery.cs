using Catalog.Application.Common;
using Catalog.Shared.Contracts.Scrum;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Application.Scrum.Repositories.Queries;

public sealed record GetRepositoryByIdQuery(
    Guid Id,
    Guid CurrentUserId,
    bool IsAdmin) : IRequest<RepositoryDetailDto?>;

public sealed class GetRepositoryByIdHandler
    : IRequestHandler<GetRepositoryByIdQuery, RepositoryDetailDto?>
{
    private readonly IReadOnlyDbContext _db;

    public GetRepositoryByIdHandler(IReadOnlyDbContext db) => _db = db;

    public async Task<RepositoryDetailDto?> Handle(GetRepositoryByIdQuery q, CancellationToken ct)
    {
        var repo = await _db.ScrumRepositories.FirstOrDefaultAsync(x => x.Id == q.Id, ct);
        if (repo is null) return null;
        if (repo.OwnerUserId != q.CurrentUserId && !q.IsAdmin) return null;

        var backlogs = await _db.ScrumBacklogs
            .Where(x => x.RepositoryId == q.Id)
            .Select(x => new BacklogDto(
                x.Id, x.RepositoryId, x.Name, x.Description, x.CreatedUtc,
                _db.ScrumWorkItems.Count(w => w.BacklogId == x.Id)))
            .ToListAsync(ct);

        var boards = await _db.ScrumBoards
            .Where(x => x.RepositoryId == q.Id)
            .Select(x => new BoardDto(
                x.Id, x.RepositoryId, x.Name, x.Description, x.CreatedUtc,
                x.Columns.Select(c => new BoardColumnDto(c.Key, c.Name, c.Order, c.WipLimit))
                    .OrderBy(c => c.Order)
                    .ToList()))
            .ToListAsync(ct);

        return new RepositoryDetailDto(
            repo.Id, repo.Name, repo.Key, repo.Description, repo.OwnerUserId, repo.CreatedUtc, repo.UpdatedUtc,
            backlogs, boards);
    }
}
