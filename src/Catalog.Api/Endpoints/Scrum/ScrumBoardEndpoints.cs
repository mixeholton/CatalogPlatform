using System.Security.Claims;
using Catalog.Application.Scrum.Boards.Commands;
using Catalog.Application.Scrum.Boards.Queries;
using Catalog.Shared.Contracts.Scrum;
using MediatR;

namespace Catalog.Api.Endpoints.Scrum;

public static class ScrumBoardEndpoints
{
    public static IEndpointRouteBuilder MapScrumBoards(this IEndpointRouteBuilder app)
    {
        var repos = app.MapGroup("/api/v1/scrum/repositories/{repoId:guid}/boards")
            .WithTags("Scrum Boards")
            .RequireAuthorization("UserOrAdmin");

        repos.MapGet("/", async (Guid repoId, ClaimsPrincipal principal, IMediator m, CancellationToken ct) =>
        {
            var (userId, _, isAdmin) = principal.CurrentUser();
            return Results.Ok(await m.Send(new GetBoardsForRepositoryQuery(repoId, userId, isAdmin), ct));
        });

        repos.MapPost("/", async (Guid repoId, CreateBoardRequest req, ClaimsPrincipal principal, IMediator m, CancellationToken ct) =>
        {
            var (userId, roles, _) = principal.CurrentUser();
            var id = await m.Send(new CreateBoardCommand(repoId, req.Name, req.Description, req.Columns, userId, roles), ct);
            return Results.Created($"/api/v1/scrum/boards/{id}", new { id });
        });

        var g = app.MapGroup("/api/v1/scrum/boards")
            .WithTags("Scrum Boards")
            .RequireAuthorization("UserOrAdmin");

        g.MapGet("/{id:guid}", async (
            Guid id,
            ClaimsPrincipal principal,
            IMediator m,
            string? type = null,
            string? priority = null,
            Guid? assigneeUserId = null,
            string? search = null,
            string? sort = null,
            CancellationToken ct = default) =>
        {
            var (userId, _, isAdmin) = principal.CurrentUser();
            return await m.Send(new GetBoardByIdQuery(id, userId, isAdmin, type, priority, assigneeUserId, search, sort), ct) is { } dto
                ? Results.Ok(dto) : Results.NotFound();
        });

        g.MapPut("/{id:guid}", async (Guid id, UpdateBoardRequest req, ClaimsPrincipal principal, IMediator m, CancellationToken ct) =>
        {
            var (userId, roles, _) = principal.CurrentUser();
            await m.Send(new UpdateBoardCommand(id, req.Name, req.Description, userId, roles), ct);
            return Results.NoContent();
        });

        g.MapPut("/{id:guid}/columns", async (Guid id, UpdateBoardColumnsRequest req, ClaimsPrincipal principal, IMediator m, CancellationToken ct) =>
        {
            var (userId, roles, _) = principal.CurrentUser();
            await m.Send(new UpdateBoardColumnsCommand(id, req.Columns, userId, roles), ct);
            return Results.NoContent();
        });

        g.MapDelete("/{id:guid}", async (Guid id, ClaimsPrincipal principal, IMediator m, CancellationToken ct) =>
        {
            var (userId, roles, _) = principal.CurrentUser();
            await m.Send(new DeleteBoardCommand(id, userId, roles), ct);
            return Results.NoContent();
        });

        return app;
    }
}
