using System.Security.Claims;
using Catalog.Application.Scrum.Repositories.Commands;
using Catalog.Application.Scrum.Repositories.Queries;
using Catalog.Shared.Contracts.Scrum;
using MediatR;

namespace Catalog.Api.Endpoints.Scrum;

public static class ScrumRepositoryEndpoints
{
    public static IEndpointRouteBuilder MapScrumRepositories(this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/api/v1/scrum/repositories")
            .WithTags("Scrum Repositories")
            .RequireAuthorization("UserOrAdmin");

        g.MapGet("/", async (
            ClaimsPrincipal principal,
            IMediator m,
            int page = 1, int pageSize = 24,
            string? search = null,
            string? sort = null,
            bool allUsers = false,
            CancellationToken ct = default) =>
        {
            var (userId, _, isAdmin) = principal.CurrentUser();
            return Results.Ok(await m.Send(
                new GetRepositoriesQuery(userId, isAdmin, allUsers, page, pageSize, search, sort), ct));
        });

        g.MapGet("/{id:guid}", async (Guid id, ClaimsPrincipal principal, IMediator m, CancellationToken ct) =>
        {
            var (userId, _, isAdmin) = principal.CurrentUser();
            return await m.Send(new GetRepositoryByIdQuery(id, userId, isAdmin), ct) is { } dto
                ? Results.Ok(dto) : Results.NotFound();
        });

        g.MapPost("/", async (CreateRepositoryRequest req, ClaimsPrincipal principal, IMediator m, CancellationToken ct) =>
        {
            var (userId, _, _) = principal.CurrentUser();
            var id = await m.Send(new CreateRepositoryCommand(req.Name, req.Key, req.Description, userId), ct);
            return Results.Created($"/api/v1/scrum/repositories/{id}", new { id });
        });

        g.MapPut("/{id:guid}", async (Guid id, UpdateRepositoryRequest req, ClaimsPrincipal principal, IMediator m, CancellationToken ct) =>
        {
            var (userId, roles, _) = principal.CurrentUser();
            await m.Send(new UpdateRepositoryCommand(id, req.Name, req.Description, userId, roles), ct);
            return Results.NoContent();
        });

        g.MapDelete("/{id:guid}", async (Guid id, ClaimsPrincipal principal, IMediator m, CancellationToken ct) =>
        {
            var (userId, roles, _) = principal.CurrentUser();
            await m.Send(new DeleteRepositoryCommand(id, userId, roles), ct);
            return Results.NoContent();
        });

        return app;
    }
}
