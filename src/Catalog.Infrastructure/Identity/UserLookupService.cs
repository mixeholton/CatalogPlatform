using Catalog.Application.Common;
using Catalog.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Infrastructure.Identity;

public sealed class UserLookupService : IUserLookupService
{
    private readonly CatalogDbContext _db;
    public UserLookupService(CatalogDbContext db) => _db = db;

    public async Task<string?> GetEmailAsync(Guid userId, CancellationToken ct = default)
        => await _db.Users.Where(u => u.Id == userId).Select(u => u.Email).FirstOrDefaultAsync(ct);
}
