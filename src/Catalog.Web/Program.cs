using Catalog.Helpers.Server;
using Catalog.Web.Authorization;
using Catalog.Web.Components;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;
using Microsoft.AspNetCore.Components.Authorization;

var builder = WebApplication.CreateBuilder(args);

// Razor components with interactive server rendering.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// HttpContext access (used by ICurrentUserService).
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

// Persistent login session: a refresh token is stored in a long-lived auth cookie
// (set via SessionEndpoints after login), so a session survives page reloads, new
// tabs, and browser restarts — see TokenAuthStateProvider for how it's restored.
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "catalog_session";
        options.ExpireTimeSpan = TimeSpan.FromDays(14);
        options.SlidingExpiration = true;
        options.LoginPath = "/login";
    });
builder.Services.AddSingleton<SessionHandoffStore>();

// The HTTP-level AuthorizationMiddleware would otherwise deny the (single,
// catch-all) Razor Components endpoint based on its aggregated [Authorize]
// metadata and then try to Challenge. Bypass it — Blazor's AuthorizeRouteView
// (below) does the real per-page check against TokenAuthStateProvider.
builder.Services.AddSingleton<IAuthorizationMiddlewareResultHandler, BlazorAuthorizationMiddlewareResultHandler>();

// Per-circuit auth state, backed by the JWT from the Catalog API.
// Every page is marked [Authorize] (including Home); unauthenticated
// requests are redirected to /login via RedirectToLogin.
builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<TokenAuthStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp => sp.GetRequiredService<TokenAuthStateProvider>());

// Toast service (singleton — UI-level state).
builder.Services.AddScoped<IToastService, ToastService>();

// Typed HttpClient that points at the Catalog API.
builder.Services.AddHttpClient<IApiClient, ApiClient>(client =>
{
    var apiBase = builder.Configuration["ApiBaseUrl"] ?? "https://localhost:5443";
    client.BaseAddress = new Uri(apiBase);
})
.ConfigurePrimaryHttpMessageHandler(() =>
{
    var handler = new HttpClientHandler();
    // The API's self-signed dev/CI certificate isn't in the trust store, which
    // would break server-side calls to it. Accept untrusted certs ONLY when the
    // API is on loopback (local dev / CI). Real remote hosts are still validated.
    handler.ServerCertificateCustomValidationCallback = (msg, _, _, errors) =>
        errors == System.Net.Security.SslPolicyErrors.None ||
        msg.RequestUri?.Host is "localhost" or "127.0.0.1" or "[::1]";
    return handler;
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapSession();

app.MapRazorComponents<App>()
   .AddInteractiveServerRenderMode();

app.Run();
