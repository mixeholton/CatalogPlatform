using System.Security.Claims;
using Catalog.Application.Scrum.WorkItems.Commands;
using Catalog.Application.Scrum.WorkItems.Queries;
using Catalog.Shared.Contracts.Scrum;
using MediatR;

namespace Catalog.Api.Endpoints.Scrum;

public static class ScrumWorkItemEndpoints
{
    public static IEndpointRouteBuilder MapScrumWorkItems(this IEndpointRouteBuilder app)
    {
        var repos = app.MapGroup("/api/v1/scrum/repositories/{repoId:guid}/work-items")
            .WithTags("Scrum Work Items")
            .RequireAuthorization("UserOrAdmin");

        repos.MapGet("/", async (
            Guid repoId,
            ClaimsPrincipal principal,
            IMediator m,
            int page = 1, int pageSize = 50,
            string? search = null,
            string? type = null,
            string? status = null,
            string? priority = null,
            Guid? assigneeUserId = null,
            bool? unassigned = null,
            Guid? backlogId = null,
            bool? noBacklog = null,
            string? sort = null,
            CancellationToken ct = default) =>
        {
            var (userId, _, isAdmin) = principal.CurrentUser();
            return Results.Ok(await m.Send(new GetWorkItemsForRepositoryQuery(
                repoId, userId, isAdmin, page, pageSize, search, type, status, priority,
                assigneeUserId, unassigned, backlogId, noBacklog, sort), ct));
        });

        repos.MapPost("/", async (Guid repoId, CreateWorkItemRequest req, ClaimsPrincipal principal, IMediator m, CancellationToken ct) =>
        {
            var (userId, roles, _) = principal.CurrentUser();
            var id = await m.Send(new CreateWorkItemCommand(
                repoId, req.BacklogId, req.Type, req.Title, req.Description, req.Status, req.Priority,
                req.StoryPoints, req.AssigneeUserId, req.ParentId, req.SprintId, req.StartDateUtc, req.DueDateUtc,
                req.PercentComplete, userId, roles), ct);
            return Results.Created($"/api/v1/scrum/work-items/{id}", new { id });
        });

        var g = app.MapGroup("/api/v1/scrum/work-items")
            .WithTags("Scrum Work Items")
            .RequireAuthorization("UserOrAdmin");

        g.MapGet("/{id:guid}", async (Guid id, ClaimsPrincipal principal, IMediator m, CancellationToken ct) =>
        {
            var (userId, _, isAdmin) = principal.CurrentUser();
            return await m.Send(new GetWorkItemByIdQuery(id, userId, isAdmin), ct) is { } dto
                ? Results.Ok(dto) : Results.NotFound();
        });

        g.MapPut("/{id:guid}", async (Guid id, UpdateWorkItemRequest req, ClaimsPrincipal principal, IMediator m, CancellationToken ct) =>
        {
            var (userId, roles, _) = principal.CurrentUser();
            await m.Send(new UpdateWorkItemCommand(
                id, req.Title, req.Description, req.Type, req.Priority, req.StoryPoints,
                req.AssigneeUserId, req.BacklogId, req.ParentId, req.SprintId, req.StartDateUtc, req.DueDateUtc,
                req.PercentComplete, userId, roles), ct);
            return Results.NoContent();
        });

        g.MapDelete("/{id:guid}", async (Guid id, ClaimsPrincipal principal, IMediator m, CancellationToken ct) =>
        {
            var (userId, roles, _) = principal.CurrentUser();
            await m.Send(new DeleteWorkItemCommand(id, userId, roles), ct);
            return Results.NoContent();
        });

        g.MapPatch("/{id:guid}/move", async (Guid id, MoveWorkItemRequest req, ClaimsPrincipal principal, IMediator m, CancellationToken ct) =>
        {
            var (userId, roles, _) = principal.CurrentUser();
            await m.Send(new MoveWorkItemCommand(id, req.NewStatus, req.NewRank, userId, roles), ct);
            return Results.NoContent();
        });

        g.MapPost("/{id:guid}/commits", async (Guid id, AddCommitLinkRequest req, ClaimsPrincipal principal, IMediator m, CancellationToken ct) =>
        {
            var (userId, roles, _) = principal.CurrentUser();
            var linkId = await m.Send(new AddWorkItemCommitLinkCommand(
                id, req.Sha, req.Message, req.Url, req.Author, req.CommittedUtc, userId, roles), ct);
            return Results.Created($"/api/v1/scrum/work-items/{id}", new { id = linkId });
        });

        g.MapDelete("/{id:guid}/commits/{commitLinkId:guid}", async (Guid id, Guid commitLinkId, ClaimsPrincipal principal, IMediator m, CancellationToken ct) =>
        {
            var (userId, roles, _) = principal.CurrentUser();
            await m.Send(new RemoveWorkItemCommitLinkCommand(id, commitLinkId, userId, roles), ct);
            return Results.NoContent();
        });

        g.MapPost("/{id:guid}/dependencies", async (Guid id, AddDependencyRequest req, ClaimsPrincipal principal, IMediator m, CancellationToken ct) =>
        {
            var (userId, roles, _) = principal.CurrentUser();
            var depId = await m.Send(new AddWorkItemDependencyCommand(id, req.DependsOnWorkItemId, userId, roles), ct);
            return Results.Created($"/api/v1/scrum/work-items/{id}", new { id = depId });
        });

        g.MapDelete("/{id:guid}/dependencies/{dependencyId:guid}", async (Guid id, Guid dependencyId, ClaimsPrincipal principal, IMediator m, CancellationToken ct) =>
        {
            var (userId, roles, _) = principal.CurrentUser();
            await m.Send(new RemoveWorkItemDependencyCommand(id, dependencyId, userId, roles), ct);
            return Results.NoContent();
        });

        return app;
    }
}
