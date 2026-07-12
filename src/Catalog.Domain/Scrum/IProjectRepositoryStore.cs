using Catalog.Domain.Common;

namespace Catalog.Domain.Scrum;

public interface IProjectRepositoryStore : IRepository<ProjectRepository>
{
    Task<bool> ExistsWithKeyAsync(string key, CancellationToken ct = default);
}
