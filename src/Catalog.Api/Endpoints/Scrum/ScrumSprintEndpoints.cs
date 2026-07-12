using System.Security.Claims;
using Catalog.Application.Scrum.Sprints.Commands;
using Catalog.Application.Scrum.Sprints.Queries;
using Catalog.Shared.Contracts.Scrum;
using MediatR;

namespace Catalog.Api.Endpoints.Scrum;

public static class ScrumSprintEndpoints
{
    public static IEndpointRouteBuilder MapScrumSprints(this IEndpointRouteBuilder app)
    {
        var repos = app.MapGroup("/api/v1/scrum/repositories/{repoId:guid}/sprints")
            .WithTags("Scrum Sprints")
            .RequireAuthorization("UserOrAdmin");

        repos.MapGet("/", async (Guid repoId, ClaimsPrincipal principal, IMediator m, CancellationToken ct) =>
        {
            var (userId, _, isAdmin) = principal.CurrentUser();
            return Results.Ok(await m.Send(new GetSprintsForRepositoryQuery(repoId, userId, isAdmin), ct));
        });

        repos.MapPost("/", async (Guid repoId, CreateSprintRequest req, ClaimsPrincipal principal, IMediator m, CancellationToken ct) =>
        {
            var (userId, roles, _) = principal.CurrentUser();
            var id = await m.Send(new CreateSprintCommand(repoId, req.Name, req.Goal, req.StartDateUtc, req.EndDateUtc, userId, roles), ct);
            return Results.Created($"/api/v1/scrum/sprints/{id}", new { id });
        });

        var g = app.MapGroup("/api/v1/scrum/sprints")
            .WithTags("Scrum Sprints")
            .RequireAuthorization("UserOrAdmin");

        g.MapPut("/{id:guid}", async (Guid id, UpdateSprintRequest req, ClaimsPrincipal principal, IMediator m, CancellationToken ct) =>
        {
            var (userId, roles, _) = principal.CurrentUser();
            await m.Send(new UpdateSprintCommand(id, req.Name, req.Goal, req.StartDateUtc, req.EndDateUtc, userId, roles), ct);
            return Results.NoContent();
        });

        g.MapDelete("/{id:guid}", async (Guid id, ClaimsPrincipal principal, IMediator m, CancellationToken ct) =>
        {
            var (userId, roles, _) = principal.CurrentUser();
            await m.Send(new DeleteSprintCommand(id, userId, roles), ct);
            return Results.NoContent();
        });

        return app;
    }
}
