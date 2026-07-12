using Catalog.Domain.Scrum;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Infrastructure.Persistence.Repositories;

public sealed class SprintRepository : ISprintRepository
{
    private readonly CatalogDbContext _db;
    public SprintRepository(CatalogDbContext db) => _db = db;

    public Task<Sprint?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => _db.ScrumSprints.FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task AddAsync(Sprint entity, CancellationToken ct = default)
        => await _db.ScrumSprints.AddAsync(entity, ct);

    public void Update(Sprint entity) => _db.ScrumSprints.Update(entity);

    public void Remove(Sprint entity) => _db.ScrumSprints.Remove(entity);
}
