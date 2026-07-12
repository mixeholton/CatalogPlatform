namespace Catalog.Shared.Contracts.Auth;

public sealed record RegisterRequest(string Email, string UserName, string Password);

public sealed record LoginRequest(string Email, string Password);

/// <summary>
/// Login response — either tokens (no 2FA) or a 2FA challenge (must call /verify next).
/// Exactly one of (AccessToken+RefreshToken) or ChallengeId is populated.
/// </summary>
public sealed record LoginResponse(
    bool RequiresTwoFactor,
    Guid? ChallengeId,
    DateTime? ChallengeExpiresUtc,
    string? AccessToken,
    string? RefreshToken,
    DateTime? ExpiresAtUtc,
    string? UserName,
    IReadOnlyList<string>? Roles);

/// <summary>Final step of 2FA login — exchanges a challenge ID + code for tokens.</summary>
public sealed record VerifyTwoFactorRequest(Guid ChallengeId, string Code);

/// <summary>Successful auth response — tokens issued.</summary>
public sealed record AuthTokenResponse(
    string AccessToken,
    string RefreshToken,
    DateTime ExpiresAtUtc,
    string UserName,
    IReadOnlyList<string> Roles);

public sealed record RefreshRequest(string RefreshToken);

/// <summary>Toggle 2FA on the current account (admin can do it on first login).</summary>
public sealed record SetTwoFactorRequest(bool Enabled);
