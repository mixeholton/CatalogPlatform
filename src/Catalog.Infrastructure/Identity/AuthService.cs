using System.Security.Cryptography;
using System.Text;
using Catalog.Application.Auth;
using Catalog.Application.Email;
using Catalog.Infrastructure.Persistence;
using Catalog.Shared.Contracts.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Catalog.Infrastructure.Identity;

public sealed class AuthService : IAuthService
{
    private readonly UserManager<AppUser> _users;
    private readonly RoleManager<AppRole> _roles;
    private readonly IJwtTokenService _jwt;
    private readonly JwtOptions _opt;
    private readonly CatalogDbContext _db;
    private readonly IEmailSender _email;

    private static readonly TimeSpan ChallengeLifetime = TimeSpan.FromMinutes(5);
    private const int MaxAttemptsPerChallenge = 5;

    public AuthService(
        UserManager<AppUser> users,
        RoleManager<AppRole> roles,
        IJwtTokenService jwt,
        IOptions<JwtOptions> opt,
        CatalogDbContext db,
        IEmailSender email)
    {
        _users = users;
        _roles = roles;
        _jwt = jwt;
        _opt = opt.Value;
        _db = db;
        _email = email;
    }

    // ────────────────────────────────────────────────────────────
    // Register
    // ────────────────────────────────────────────────────────────

    public async Task<AuthTokenResponse> RegisterAsync(string email, string userName, string password, CancellationToken ct = default)
    {
        if (await _users.FindByEmailAsync(email) is not null)
            throw new AuthException("An account with this email already exists.");

        var user = new AppUser
        {
            Id = Guid.NewGuid(),
            Email = email,
            UserName = userName,
            EmailConfirmed = true
        };

        var result = await _users.CreateAsync(user, password);
        if (!result.Succeeded)
            throw new AuthException(string.Join("; ", result.Errors.Select(e => e.Description)));

        var isFirst = (await _users.Users.CountAsync(ct)) == 1;
        var role = isFirst ? Roles.Admin : Roles.User;
        await _users.AddToRoleAsync(user, role);

        return await IssueTokensAsync(user, ct);
    }

    // ────────────────────────────────────────────────────────────
    // Login (step 1 — credentials)
    // ────────────────────────────────────────────────────────────

    public async Task<LoginResponse> LoginAsync(string email, string password, CancellationToken ct = default)
    {
        var user = await _users.FindByEmailAsync(email)
            ?? throw new AuthException("Invalid email or password.");

        if (await _users.IsLockedOutAsync(user))
            throw new AuthException("Account is locked. Please try again later.");

        var ok = await _users.CheckPasswordAsync(user, password);
        if (!ok)
        {
            await _users.AccessFailedAsync(user);
            throw new AuthException("Invalid email or password.");
        }

        await _users.ResetAccessFailedCountAsync(user);

        // No 2FA → issue tokens directly.
        if (!user.TwoFactorEnabled)
        {
            var tokens = await IssueTokensAsync(user, ct);
            return new LoginResponse(
                RequiresTwoFactor: false,
                ChallengeId: null,
                ChallengeExpiresUtc: null,
                AccessToken: tokens.AccessToken,
                RefreshToken: tokens.RefreshToken,
                ExpiresAtUtc: tokens.ExpiresAtUtc,
                UserName: tokens.UserName,
                Roles: tokens.Roles);
        }

        // 2FA → generate code, email it, return a challenge id.
        var (code, hash) = GenerateCode();
        var challenge = new LoginChallenge
        {
            UserId = user.Id,
            CodeHash = hash,
            ExpiresUtc = DateTime.UtcNow.Add(ChallengeLifetime)
        };
        _db.LoginChallenges.Add(challenge);
        await _db.SaveChangesAsync(ct);

        await SendVerificationCodeAsync(user, code, ct);

        return new LoginResponse(
            RequiresTwoFactor: true,
            ChallengeId: challenge.Id,
            ChallengeExpiresUtc: challenge.ExpiresUtc,
            AccessToken: null,
            RefreshToken: null,
            ExpiresAtUtc: null,
            UserName: null,
            Roles: null);
    }

    // ────────────────────────────────────────────────────────────
    // Login (step 2 — verify code)
    // ────────────────────────────────────────────────────────────

    public async Task<AuthTokenResponse> VerifyTwoFactorAsync(Guid challengeId, string code, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new AuthException("Verification code is required.");

        var challenge = await _db.LoginChallenges.FirstOrDefaultAsync(c => c.Id == challengeId, ct)
            ?? throw new AuthException("Invalid or expired challenge.");

        if (challenge.IsConsumed)
            throw new AuthException("This challenge has already been used.");

        if (challenge.ExpiresUtc < DateTime.UtcNow)
            throw new AuthException("Verification code expired. Please log in again.");

        if (challenge.AttemptCount >= MaxAttemptsPerChallenge)
        {
            challenge.IsConsumed = true;
            await _db.SaveChangesAsync(ct);
            throw new AuthException("Too many incorrect attempts. Please log in again.");
        }

        challenge.AttemptCount++;
        var hash = HashCode(code.Trim());
        if (!CryptographicOperations.FixedTimeEquals(
                Encoding.ASCII.GetBytes(hash),
                Encoding.ASCII.GetBytes(challenge.CodeHash)))
        {
            await _db.SaveChangesAsync(ct);
            throw new AuthException("Invalid verification code.");
        }

        challenge.IsConsumed = true;
        await _db.SaveChangesAsync(ct);

        var user = await _users.FindByIdAsync(challenge.UserId.ToString())
            ?? throw new AuthException("Account no longer exists.");

        return await IssueTokensAsync(user, ct);
    }

    // ────────────────────────────────────────────────────────────
    // Refresh
    // ────────────────────────────────────────────────────────────

    public async Task<AuthTokenResponse> RefreshAsync(string refreshToken, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
            throw new AuthException("Refresh token is required.");

        var hash = _jwt.HashRefreshToken(refreshToken);

        var user = await _users.Users.FirstOrDefaultAsync(u => u.RefreshTokenHash == hash, ct)
            ?? throw new AuthException("Invalid refresh token.");

        if (user.RefreshTokenExpiresUtc is null || user.RefreshTokenExpiresUtc < DateTime.UtcNow)
            throw new AuthException("Refresh token has expired.");

        return await IssueTokensAsync(user, ct);
    }

    // ────────────────────────────────────────────────────────────
    // Toggle 2FA
    // ────────────────────────────────────────────────────────────

    public async Task SetTwoFactorEnabledAsync(Guid userId, bool enabled, CancellationToken ct = default)
    {
        var user = await _users.FindByIdAsync(userId.ToString())
            ?? throw new AuthException("User not found.");
        var res = await _users.SetTwoFactorEnabledAsync(user, enabled);
        if (!res.Succeeded)
            throw new AuthException(string.Join("; ", res.Errors.Select(e => e.Description)));
    }

    // ────────────────────────────────────────────────────────────
    // Helpers
    // ────────────────────────────────────────────────────────────

    private async Task<AuthTokenResponse> IssueTokensAsync(AppUser user, CancellationToken ct)
    {
        var roles = await _users.GetRolesAsync(user);
        var (access, expires) = _jwt.CreateAccessToken(user, roles);

        var refresh = _jwt.CreateRefreshToken();
        user.RefreshTokenHash = _jwt.HashRefreshToken(refresh);
        user.RefreshTokenExpiresUtc = DateTime.UtcNow.AddDays(_opt.RefreshDays);
        await _users.UpdateAsync(user);

        return new AuthTokenResponse(access, refresh, expires, user.UserName ?? string.Empty, roles.ToList());
    }

    private static (string Code, string Hash) GenerateCode()
    {
        // Cryptographically random 6-digit code (000000–999999, leading zeros preserved).
        var n = RandomNumberGenerator.GetInt32(0, 1_000_000);
        var code = n.ToString("D6");
        return (code, HashCode(code));
    }

    private static string HashCode(string code)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(code));
        return Convert.ToHexString(bytes);
    }

    private async Task SendVerificationCodeAsync(AppUser user, string code, CancellationToken ct)
    {
        var subject = "Your Catalog verification code";
        var body =
            $"Hello {user.UserName},\n\n" +
            $"Your verification code is: {code}\n\n" +
            $"It will expire in 5 minutes. If you didn't try to log in, you can ignore this email.\n\n" +
            $"— Catalog Platform";

        await _email.SendAsync(user.Email!, subject, body, ct);
    }
}
