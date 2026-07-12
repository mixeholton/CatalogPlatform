using Catalog.Shared.Contracts.Auth;

namespace Catalog.Application.Auth;

public interface IAuthService
{
    Task<AuthTokenResponse> RegisterAsync(string email, string userName, string password, CancellationToken ct = default);

    /// <summary>
    /// Step 1 of login. Returns tokens directly when 2FA is off, or a challenge
    /// id when 2FA is on (caller then sends a verification code via VerifyTwoFactorAsync).
    /// </summary>
    Task<LoginResponse> LoginAsync(string email, string password, CancellationToken ct = default);

    /// <summary>Step 2 of login — exchange a challenge id + 6-digit code for tokens.</summary>
    Task<AuthTokenResponse> VerifyTwoFactorAsync(Guid challengeId, string code, CancellationToken ct = default);

    Task<AuthTokenResponse> RefreshAsync(string refreshToken, CancellationToken ct = default);

    /// <summary>Enable or disable 2FA for the user with the given id.</summary>
    Task SetTwoFactorEnabledAsync(Guid userId, bool enabled, CancellationToken ct = default);
}

public sealed class AuthException : Exception
{
    public AuthException(string message) : base(message) { }
}
