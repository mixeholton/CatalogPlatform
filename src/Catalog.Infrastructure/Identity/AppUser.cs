using Microsoft.AspNetCore.Identity;

namespace Catalog.Infrastructure.Identity;

public sealed class AppUser : IdentityUser<Guid>
{
    public string? RefreshTokenHash { get; set; }
    public DateTime? RefreshTokenExpiresUtc { get; set; }
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
}

public sealed class AppRole : IdentityRole<Guid>
{
    public AppRole() { }
    public AppRole(string name) : base(name) { }
}

public static class Roles
{
    public const string Admin = "Admin";
    public const string User = "User";
    public const string Reader = "Reader";

    public static IReadOnlyList<string> All { get; } = new[] { Admin, User, Reader };
}
