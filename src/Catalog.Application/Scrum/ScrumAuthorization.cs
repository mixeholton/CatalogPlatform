using Catalog.Domain.Scrum;

namespace Catalog.Application.Scrum;

public static class ScrumAuthorization
{
    public static void EnsureCanAccess(ProjectRepository repo, Guid userId, IReadOnlyCollection<string> roles)
        => repo.EnsureOwnedBy(userId, roles);

    public static bool IsAdmin(IReadOnlyCollection<string> roles) => roles.Contains("Admin");
}
