using Catalog.Domain.Scrum;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Infrastructure.Persistence.Repositories;

public sealed class WorkItemRepository : IWorkItemRepository
{
    private readonly CatalogDbContext _db;
    public WorkItemRepository(CatalogDbContext db) => _db = db;

    public Task<WorkItem?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => _db.ScrumWorkItems.FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task AddAsync(WorkItem entity, CancellationToken ct = default)
        => await _db.ScrumWorkItems.AddAsync(entity, ct);

    public void Update(WorkItem entity) => _db.ScrumWorkItems.Update(entity);

    public void Remove(WorkItem entity) => _db.ScrumWorkItems.Remove(entity);

    public async Task<int> GetMaxRankAsync(Guid repositoryId, string status, CancellationToken ct = default)
    {
        var max = await _db.ScrumWorkItems
            .Where(x => x.RepositoryId == repositoryId && x.Status == status)
            .Select(x => (int?)x.Rank)
            .MaxAsync(ct);

        return max ?? 0;
    }

    public async Task<IReadOnlyDictionary<Guid, IReadOnlyList<Guid>>> GetDependencyGraphAsync(Guid repositoryId, CancellationToken ct = default)
    {
        var items = await _db.ScrumWorkItems.Where(x => x.RepositoryId == repositoryId).ToListAsync(ct);
        return items.ToDictionary(x => x.Id, x => (IReadOnlyList<Guid>)x.Dependencies.Select(d => d.DependsOnWorkItemId).ToList());
    }
}
