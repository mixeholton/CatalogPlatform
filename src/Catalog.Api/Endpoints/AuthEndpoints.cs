using System.Security.Claims;
using Catalog.Application.Auth.Commands;
using Catalog.Shared.Contracts.Auth;
using MediatR;

namespace Catalog.Api.Endpoints;

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuth(this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/api/v1/auth").WithTags("Auth");

        g.MapPost("/register", async (RegisterRequest req, IMediator m, CancellationToken ct) =>
        {
            var result = await m.Send(new RegisterCommand(req.Email, req.UserName, req.Password), ct);
            return Results.Ok(result);
        }).AllowAnonymous().WithName("Register");

        // Step 1 — credentials. Returns either tokens or a 2FA challenge.
        g.MapPost("/login", async (LoginRequest req, IMediator m, CancellationToken ct) =>
        {
            var result = await m.Send(new LoginCommand(req.Email, req.Password), ct);
            return Results.Ok(result);
        }).AllowAnonymous().WithName("Login");

        // Step 2 — verify the 6-digit code from the email.
        g.MapPost("/login/verify", async (VerifyTwoFactorRequest req, IMediator m, CancellationToken ct) =>
        {
            var result = await m.Send(new VerifyTwoFactorCommand(req.ChallengeId, req.Code), ct);
            return Results.Ok(result);
        }).AllowAnonymous().WithName("VerifyTwoFactor");

        g.MapPost("/refresh", async (RefreshRequest req, IMediator m, CancellationToken ct) =>
        {
            var result = await m.Send(new RefreshTokenCommand(req.RefreshToken), ct);
            return Results.Ok(result);
        }).AllowAnonymous().WithName("RefreshToken");

        // Toggle 2FA on the currently authenticated user.
        g.MapPost("/2fa", async (SetTwoFactorRequest req, ClaimsPrincipal user, IMediator m, CancellationToken ct) =>
        {
            var sub = user.FindFirst(ClaimTypes.NameIdentifier)?.Value
                   ?? user.FindFirst("sub")?.Value;
            if (!Guid.TryParse(sub, out var userId))
                return Results.Unauthorized();

            await m.Send(new SetTwoFactorCommand(userId, req.Enabled), ct);
            return Results.Ok(new { req.Enabled });
        }).RequireAuthorization("ReaderOrAbove").WithName("SetTwoFactor");

        return app;
    }
}
