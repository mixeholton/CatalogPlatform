using System.Security.Claims;
using Catalog.Application.Scrum.Backlogs.Commands;
using Catalog.Application.Scrum.Backlogs.Queries;
using Catalog.Shared.Contracts.Scrum;
using MediatR;

namespace Catalog.Api.Endpoints.Scrum;

public static class ScrumBacklogEndpoints
{
    public static IEndpointRouteBuilder MapScrumBacklogs(this IEndpointRouteBuilder app)
    {
        var repos = app.MapGroup("/api/v1/scrum/repositories/{repoId:guid}/backlogs")
            .WithTags("Scrum Backlogs")
            .RequireAuthorization("UserOrAdmin");

        repos.MapGet("/", async (Guid repoId, ClaimsPrincipal principal, IMediator m, CancellationToken ct) =>
        {
            var (userId, _, isAdmin) = principal.CurrentUser();
            return Results.Ok(await m.Send(new GetBacklogsForRepositoryQuery(repoId, userId, isAdmin), ct));
        });

        repos.MapPost("/", async (Guid repoId, CreateBacklogRequest req, ClaimsPrincipal principal, IMediator m, CancellationToken ct) =>
        {
            var (userId, roles, _) = principal.CurrentUser();
            var id = await m.Send(new CreateBacklogCommand(repoId, req.Name, req.Description, userId, roles), ct);
            return Results.Created($"/api/v1/scrum/backlogs/{id}", new { id });
        });

        var g = app.MapGroup("/api/v1/scrum/backlogs")
            .WithTags("Scrum Backlogs")
            .RequireAuthorization("UserOrAdmin");

        g.MapGet("/{id:guid}", async (Guid id, ClaimsPrincipal principal, IMediator m, CancellationToken ct) =>
        {
            var (userId, _, isAdmin) = principal.CurrentUser();
            return await m.Send(new GetBacklogByIdQuery(id, userId, isAdmin), ct) is { } dto
                ? Results.Ok(dto) : Results.NotFound();
        });

        g.MapPut("/{id:guid}", async (Guid id, UpdateBacklogRequest req, ClaimsPrincipal principal, IMediator m, CancellationToken ct) =>
        {
            var (userId, roles, _) = principal.CurrentUser();
            await m.Send(new UpdateBacklogCommand(id, req.Name, req.Description, userId, roles), ct);
            return Results.NoContent();
        });

        g.MapDelete("/{id:guid}", async (Guid id, ClaimsPrincipal principal, IMediator m, CancellationToken ct) =>
        {
            var (userId, roles, _) = principal.CurrentUser();
            await m.Send(new DeleteBacklogCommand(id, userId, roles), ct);
            return Results.NoContent();
        });

        g.MapGet("/{id:guid}/items", async (
            Guid id,
            ClaimsPrincipal principal,
            IMediator m,
            int page = 1, int pageSize = 50,
            string? search = null,
            string? type = null,
            string? status = null,
            string? priority = null,
            Guid? assigneeUserId = null,
            bool? unassigned = null,
            string? sort = null,
            CancellationToken ct = default) =>
        {
            var (userId, _, isAdmin) = principal.CurrentUser();
            return Results.Ok(await m.Send(new GetBacklogItemsQuery(
                id, userId, isAdmin, page, pageSize, search, type, status, priority, assigneeUserId, unassigned, sort), ct));
        });

        return app;
    }
}
