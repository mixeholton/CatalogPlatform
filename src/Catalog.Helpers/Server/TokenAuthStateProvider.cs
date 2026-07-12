using System.Security.Claims;
using Catalog.Shared.Contracts.Auth;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Http;

namespace Catalog.Helpers.Server;

/// <summary>
/// Per-circuit authentication state backed by the JWT obtained from the Catalog API.
///
/// A long-lived refresh token is mirrored into a persistent auth cookie (issued via
/// Catalog.Web.Authorization.SessionEndpoints right after login). On every fresh
/// request, the cookie's refresh token is exchanged for a new access/refresh token
/// pair while HttpContext is still available (static SSR / prerender) — the result is
/// then handed to the interactive circuit via PersistentComponentState, since
/// HttpContext is not reliably available once the circuit is live. This is what lets a
/// session survive page reloads, new tabs, and browser restarts without logging in
/// again, for up to the refresh token's lifetime.
/// </summary>
public sealed class TokenAuthStateProvider : AuthenticationStateProvider
{
    public const string RefreshTokenClaimType = "rt";
    private const string PersistKey = "TokenAuthStateProvider.Token";

    private static readonly ClaimsPrincipal Anonymous = new(new ClaimsIdentity());

    private readonly PersistentComponentState _componentState;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IApiClient _api;
    private ClaimsPrincipal _current = Anonymous;
    private Task? _restore;

    public TokenAuthStateProvider(PersistentComponentState componentState, IHttpContextAccessor httpContextAccessor, IApiClient api)
    {
        _componentState = componentState;
        _httpContextAccessor = httpContextAccessor;
        _api = api;
    }

    public AuthTokenResponse? CurrentToken { get; private set; }

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        _restore ??= RestoreAsync();
        await _restore;
        return new AuthenticationState(_current);
    }

    /// <summary>Applies tokens for the current circuit immediately after an interactive login.</summary>
    public void SignIn(AuthTokenResponse token)
    {
        Apply(token);
        _restore = Task.CompletedTask;
        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(_current)));
    }

    /// <summary>Clears the in-circuit state. The persistent cookie is cleared separately via /account/logout.</summary>
    public void SignOut()
    {
        CurrentToken = null;
        _current = Anonymous;
        _restore = Task.CompletedTask;
        _api.SetBearerToken(null);
        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(_current)));
    }

    private async Task RestoreAsync()
    {
        // Interactive circuit resuming from a prerendered page — the token was already
        // resolved (and the cookie refreshed) during prerender; reuse it, since
        // HttpContext is not reliably available once the circuit is live.
        if (_componentState.TryTakeFromJson<AuthTokenResponse>(PersistKey, out var persisted) && persisted is not null)
        {
            Apply(persisted);
            return;
        }

        var http = _httpContextAccessor.HttpContext;
        var refreshToken = http?.User.FindFirst(RefreshTokenClaimType)?.Value;
        if (string.IsNullOrEmpty(refreshToken)) return;

        try
        {
            var refreshed = await _api.PostAsync<RefreshRequest, AuthTokenResponse>(
                "/api/v1/auth/refresh", new RefreshRequest(refreshToken));
            if (refreshed is null) return;

            Apply(refreshed);

            // Re-issue the cookie with the rotated refresh token so the next request can restore too.
            if (!http!.Response.HasStarted)
                await SignInCookieAsync(http, refreshed);

            // Hand the resolved token to the interactive circuit, if/when it connects.
            _componentState.RegisterOnPersisting(() =>
            {
                _componentState.PersistAsJson(PersistKey, CurrentToken);
                return Task.CompletedTask;
            });
        }
        catch
        {
            // Refresh token invalid/expired, or the API is unreachable — stay anonymous.
        }
    }

    private void Apply(AuthTokenResponse token)
    {
        CurrentToken = token;
        _api.SetBearerToken(token.AccessToken);

        var claims = new List<Claim> { new(ClaimTypes.Name, token.UserName) };
        claims.AddRange(token.Roles.Select(r => new Claim(ClaimTypes.Role, r)));
        _current = new ClaimsPrincipal(new ClaimsIdentity(claims, authenticationType: "ApiToken"));
    }

    /// <summary>Writes the persistent session cookie carrying the (rotating) refresh token.</summary>
    public static Task SignInCookieAsync(HttpContext http, AuthTokenResponse token)
    {
        var claims = new List<Claim> { new(ClaimTypes.Name, token.UserName), new(RefreshTokenClaimType, token.RefreshToken) };
        claims.AddRange(token.Roles.Select(r => new Claim(ClaimTypes.Role, r)));

        var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme));
        return http.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, new AuthenticationProperties
        {
            IsPersistent = true,
            ExpiresUtc = DateTimeOffset.UtcNow.AddDays(14),
        });
    }
}
