using Catalog.Application.Common;
using Catalog.Application.Scrum.WorkItems;
using Catalog.Domain.Scrum;
using Catalog.Shared.Contracts.Scrum;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Application.Scrum.Boards.Queries;

public sealed record GetBoardByIdQuery(
    Guid Id,
    Guid CurrentUserId,
    bool IsAdmin,
    string? Type = null,
    string? Priority = null,
    Guid? AssigneeUserId = null,
    string? Search = null,
    string? Sort = null) : IRequest<BoardDetailDto?>;

public sealed class GetBoardByIdHandler
    : IRequestHandler<GetBoardByIdQuery, BoardDetailDto?>
{
    private readonly IReadOnlyDbContext _db;

    public GetBoardByIdHandler(IReadOnlyDbContext db) => _db = db;

    public async Task<BoardDetailDto?> Handle(GetBoardByIdQuery q, CancellationToken ct)
    {
        var board = await _db.ScrumBoards
            .Where(x => x.Id == q.Id)
            .Select(x => new
            {
                x.Id,
                x.RepositoryId,
                x.Name,
                x.Description,
                Columns = x.Columns.OrderBy(c => c.Order)
                    .Select(c => new BoardColumnDto(c.Key, c.Name, c.Order, c.WipLimit))
                    .ToList()
            })
            .FirstOrDefaultAsync(ct);

        if (board is null) return null;

        var repo = await _db.ScrumRepositories.FirstOrDefaultAsync(x => x.Id == board.RepositoryId, ct);
        if (repo is null) return null;
        if (repo.OwnerUserId != q.CurrentUserId && !q.IsAdmin) return null;

        var query = _db.ScrumWorkItems.Where(x => x.RepositoryId == board.RepositoryId);

        if (!string.IsNullOrWhiteSpace(q.Search))
        {
            var s = q.Search.Trim();
            query = query.Where(x => EF.Functions.Like(x.Title, $"%{s}%"));
        }

        if (!string.IsNullOrWhiteSpace(q.Type) && Enum.TryParse<WorkItemType>(q.Type, true, out var type))
            query = query.Where(x => x.Type == type);

        if (!string.IsNullOrWhiteSpace(q.Priority) && Enum.TryParse<WorkItemPriority>(q.Priority, true, out var priority))
            query = query.Where(x => x.Priority == priority);

        if (q.AssigneeUserId.HasValue)
            query = query.Where(x => x.AssigneeUserId == q.AssigneeUserId);

        var entities = await query.ToListAsync(ct);
        var items = entities.Select(WorkItemDtoMapper.ToDto).ToList();

        IEnumerable<WorkItemDto> Sort(IEnumerable<WorkItemDto> source) => q.Sort?.ToLowerInvariant() switch
        {
            "rank-desc"     => source.OrderByDescending(x => x.Rank),
            "priority"      => source.OrderByDescending(x => Enum.Parse<WorkItemPriority>(x.Priority)),
            "priority-desc" => source.OrderBy(x => Enum.Parse<WorkItemPriority>(x.Priority)),
            "title"         => source.OrderBy(x => x.Title),
            "title-desc"    => source.OrderByDescending(x => x.Title),
            "points"        => source.OrderBy(x => x.StoryPoints),
            "points-desc"   => source.OrderByDescending(x => x.StoryPoints),
            "created"       => source.OrderByDescending(x => x.CreatedUtc),
            "created-asc"   => source.OrderBy(x => x.CreatedUtc),
            _               => source.OrderBy(x => x.Rank)
        };

        var columns = board.Columns
            .Select(c => new BoardColumnWithItemsDto(
                c.Key, c.Name, c.Order, c.WipLimit,
                Sort(items.Where(i => string.Equals(i.Status, c.Key, StringComparison.OrdinalIgnoreCase))).ToList()))
            .ToList();

        return new BoardDetailDto(board.Id, board.RepositoryId, board.Name, board.Description, columns);
    }
}
