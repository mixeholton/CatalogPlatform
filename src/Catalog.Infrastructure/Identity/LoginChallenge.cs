namespace Catalog.Infrastructure.Identity;

/// <summary>
/// Tracks a pending 2FA login. The user has supplied valid credentials but
/// must still produce the emailed verification code before tokens are issued.
/// </summary>
public sealed class LoginChallenge
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public string CodeHash { get; set; } = default!;
    public DateTime ExpiresUtc { get; set; }
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
    public int AttemptCount { get; set; }
    public bool IsConsumed { get; set; }
}
