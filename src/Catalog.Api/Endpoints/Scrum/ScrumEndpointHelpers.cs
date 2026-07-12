using System.Security.Claims;

namespace Catalog.Api.Endpoints.Scrum;

internal static class ScrumEndpointHelpers
{
    public static (Guid UserId, IReadOnlyCollection<string> Roles, bool IsAdmin) CurrentUser(this ClaimsPrincipal user)
    {
        var sub = user.FindFirst(ClaimTypes.NameIdentifier)?.Value
               ?? user.FindFirst("sub")?.Value;

        var userId = Guid.TryParse(sub, out var id) ? id : Guid.Empty;

        var roles = user.FindAll(ClaimTypes.Role).Select(c => c.Value).ToArray();

        return (userId, roles, roles.Contains("Admin"));
    }
}
