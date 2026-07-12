using Catalog.Domain.Boardgames;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Infrastructure.Persistence.Repositories;

public sealed class BoardgameRepository : IBoardgameRepository
{
    private readonly CatalogDbContext _db;
    public BoardgameRepository(CatalogDbContext db) => _db = db;

    public Task<Boardgame?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => _db.Boardgames.FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task AddAsync(Boardgame entity, CancellationToken ct = default)
        => await _db.Boardgames.AddAsync(entity, ct);

    public void Update(Boardgame entity) => _db.Boardgames.Update(entity);

    public void Remove(Boardgame entity) => _db.Boardgames.Remove(entity);

    public Task<bool> ExistsWithTitleAsync(string title, CancellationToken ct = default)
        => _db.Boardgames.AnyAsync(x => x.Title == title, ct);
}
