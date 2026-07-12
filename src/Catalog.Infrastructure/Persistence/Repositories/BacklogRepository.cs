using Catalog.Domain.Scrum;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Infrastructure.Persistence.Repositories;

public sealed class BacklogRepository : IBacklogRepository
{
    private readonly CatalogDbContext _db;
    public BacklogRepository(CatalogDbContext db) => _db = db;

    public Task<Backlog?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => _db.ScrumBacklogs.FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task AddAsync(Backlog entity, CancellationToken ct = default)
        => await _db.ScrumBacklogs.AddAsync(entity, ct);

    public void Update(Backlog entity) => _db.ScrumBacklogs.Update(entity);

    public void Remove(Backlog entity) => _db.ScrumBacklogs.Remove(entity);
}
