using Catalog.Domain.Common;

namespace Catalog.Domain.Scrum;

public interface IWorkItemRepository : IRepository<WorkItem>
{
    Task<int> GetMaxRankAsync(Guid repositoryId, string status, CancellationToken ct = default);

    Task<IReadOnlyDictionary<Guid, IReadOnlyList<Guid>>> GetDependencyGraphAsync(Guid repositoryId, CancellationToken ct = default);
}
