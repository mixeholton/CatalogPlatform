using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;

namespace Catalog.Web.Authorization;

/// <summary>
/// This app's per-page auth check lives in <see cref="Catalog.Helpers.Server.TokenAuthStateProvider"/> /
/// AuthorizeRouteView, which restores session state from the auth cookie set by SessionEndpoints. The
/// (single, catch-all) Razor Components endpoint still carries aggregated [Authorize] metadata from every
/// [Authorize] page, so the default <see cref="AuthorizationMiddlewareResultHandler"/> would deny anonymous
/// requests there and try to Challenge, which throws because the cookie scheme has no challenge UI of its
/// own. Always pass the request through instead — AuthorizeRouteView/AuthorizeView perform the real check
/// and redirect to /login via RedirectToLogin when unauthenticated.
/// </summary>
public sealed class BlazorAuthorizationMiddlewareResultHandler : IAuthorizationMiddlewareResultHandler
{
    public Task HandleAsync(
        RequestDelegate next,
        HttpContext context,
        AuthorizationPolicy policy,
        PolicyAuthorizationResult authorizeResult)
        => next(context);
}
