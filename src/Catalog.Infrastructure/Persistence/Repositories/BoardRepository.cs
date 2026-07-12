using Catalog.Domain.Scrum;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Infrastructure.Persistence.Repositories;

public sealed class BoardRepository : IBoardRepository
{
    private readonly CatalogDbContext _db;
    public BoardRepository(CatalogDbContext db) => _db = db;

    public Task<Board?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => _db.ScrumBoards.FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task AddAsync(Board entity, CancellationToken ct = default)
        => await _db.ScrumBoards.AddAsync(entity, ct);

    public void Update(Board entity) => _db.ScrumBoards.Update(entity);

    public void Remove(Board entity) => _db.ScrumBoards.Remove(entity);
}
