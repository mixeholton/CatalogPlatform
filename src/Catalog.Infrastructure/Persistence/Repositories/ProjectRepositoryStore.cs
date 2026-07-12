using Catalog.Domain.Scrum;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Infrastructure.Persistence.Repositories;

public sealed class ProjectRepositoryStore : IProjectRepositoryStore
{
    private readonly CatalogDbContext _db;
    public ProjectRepositoryStore(CatalogDbContext db) => _db = db;

    public Task<ProjectRepository?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => _db.ScrumRepositories.FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task AddAsync(ProjectRepository entity, CancellationToken ct = default)
        => await _db.ScrumRepositories.AddAsync(entity, ct);

    public void Update(ProjectRepository entity) => _db.ScrumRepositories.Update(entity);

    public void Remove(ProjectRepository entity) => _db.ScrumRepositories.Remove(entity);

    public Task<bool> ExistsWithKeyAsync(string key, CancellationToken ct = default)
        => _db.ScrumRepositories.AnyAsync(x => x.Key == key, ct);
}
