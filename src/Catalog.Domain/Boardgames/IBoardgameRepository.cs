using Catalog.Domain.Common;

namespace Catalog.Domain.Boardgames;

public interface IBoardgameRepository : IRepository<Boardgame>
{
    Task<bool> ExistsWithTitleAsync(string title, CancellationToken ct = default);
}
