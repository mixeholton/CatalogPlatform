using Catalog.Helpers.Server;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace Catalog.Web.Authorization;

/// <summary>
/// Plain HTTP endpoints that write/clear the persistent session cookie. These exist because
/// HttpContext.SignInAsync/SignOutAsync can only run during a live HTTP response, which is no
/// longer the case once an interactive Blazor circuit's initial request has completed.
/// </summary>
public static class SessionEndpoints
{
    public static IEndpointRouteBuilder MapSession(this IEndpointRouteBuilder app)
    {
        // Completes a sign-in started inside an interactive circuit: exchanges a short-lived
        // handoff code for the persistent session cookie, then redirects to the original target.
        app.MapGet("/account/session/{code:guid}", async (Guid code, string? returnUrl, HttpContext http, SessionHandoffStore store) =>
        {
            if (!store.TryTake(code, out var token))
                return Results.Redirect("/login");

            await TokenAuthStateProvider.SignInCookieAsync(http, token);
            return Results.Redirect(SafeLocalPath(returnUrl));
        }).AllowAnonymous();

        // Clears the persistent session cookie.
        app.MapGet("/account/logout", async (HttpContext http) =>
        {
            await http.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Results.Redirect("/login");
        }).AllowAnonymous();

        return app;
    }

    private static string SafeLocalPath(string? returnUrl)
        => !string.IsNullOrWhiteSpace(returnUrl) && returnUrl.StartsWith('/') && !returnUrl.StartsWith("//")
            ? returnUrl
            : "/";
}
