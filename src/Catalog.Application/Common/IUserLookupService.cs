namespace Catalog.Application.Common;

public interface IUserLookupService
{
    Task<string?> GetEmailAsync(Guid userId, CancellationToken ct = default);
}
