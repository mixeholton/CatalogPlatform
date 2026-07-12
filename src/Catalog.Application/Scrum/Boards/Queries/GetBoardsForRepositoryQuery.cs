using Catalog.Application.Common;
using Catalog.Shared.Contracts.Scrum;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Application.Scrum.Boards.Queries;

public sealed record GetBoardsForRepositoryQuery(
    Guid RepositoryId,
    Guid CurrentUserId,
    bool IsAdmin) : IRequest<IReadOnlyList<BoardDto>>;

public sealed class GetBoardsForRepositoryHandler
    : IRequestHandler<GetBoardsForRepositoryQuery, IReadOnlyList<BoardDto>>
{
    private readonly IReadOnlyDbContext _db;

    public GetBoardsForRepositoryHandler(IReadOnlyDbContext db) => _db = db;

    public async Task<IReadOnlyList<BoardDto>> Handle(GetBoardsForRepositoryQuery q, CancellationToken ct)
    {
        var repo = await _db.ScrumRepositories.FirstOrDefaultAsync(x => x.Id == q.RepositoryId, ct);
        if (repo is null) return Array.Empty<BoardDto>();
        if (repo.OwnerUserId != q.CurrentUserId && !q.IsAdmin) return Array.Empty<BoardDto>();

        return await _db.ScrumBoards
            .Where(x => x.RepositoryId == q.RepositoryId)
            .OrderBy(x => x.Name)
            .Select(x => new BoardDto(
                x.Id, x.RepositoryId, x.Name, x.Description, x.CreatedUtc,
                x.Columns.Select(c => new BoardColumnDto(c.Key, c.Name, c.Order, c.WipLimit))
                    .OrderBy(c => c.Order)
                    .ToList()))
            .ToListAsync(ct);
    }
}
