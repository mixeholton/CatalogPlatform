using Catalog.Application.Boardgames.Commands;
using Catalog.Application.Boardgames.Queries;
using Catalog.Shared.Contracts.Boardgames;
using MediatR;

namespace Catalog.Api.Endpoints;

public static class BoardgameEndpoints
{
    public static IEndpointRouteBuilder MapBoardgames(this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/api/v1/boardgames").WithTags("Boardgames");

        g.MapGet("/", async (
            IMediator m,
            int page = 1, int pageSize = 24,
            string? search = null,
            int? minPlayers = null,
            int? maxPlayTimeMinutes = null,
            int? yearFrom = null, int? yearTo = null,
            string? sort = null,
            CancellationToken ct = default) =>
                Results.Ok(await m.Send(new GetBoardgamesQuery(
                    page, pageSize, search, minPlayers, maxPlayTimeMinutes, yearFrom, yearTo, sort), ct)))
         .AllowAnonymous();

        g.MapGet("/{id:guid}", async (Guid id, IMediator m, CancellationToken ct) =>
            await m.Send(new GetBoardgameByIdQuery(id), ct) is { } dto
                ? Results.Ok(dto) : Results.NotFound())
         .AllowAnonymous();

        g.MapPost("/", async (CreateBoardgameRequest req, IMediator m, CancellationToken ct) =>
        {
            var id = await m.Send(new CreateBoardgameCommand(
                req.Title, req.Description, req.MinPlayers, req.MaxPlayers,
                req.PlayTimeMinutes, req.Price, req.Currency, req.Designer, req.Publisher), ct);
            return Results.Created($"/api/v1/boardgames/{id}", new { id });
        })
         .RequireAuthorization("UserOrAdmin");

        g.MapPut("/{id:guid}", async (Guid id, UpdateBoardgameRequest req, IMediator m, CancellationToken ct) =>
        {
            await m.Send(new UpdateBoardgameCommand(
                id, req.Title, req.Description, req.MinPlayers, req.MaxPlayers,
                req.PlayTimeMinutes, req.Designer, req.Publisher), ct);
            return Results.NoContent();
        })
         .RequireAuthorization("UserOrAdmin");

        g.MapPatch("/{id:guid}/price", async (Guid id, RepriceBoardgameRequest req, IMediator m, CancellationToken ct) =>
        {
            await m.Send(new RepriceBoardgameCommand(id, req.Price, req.Currency), ct);
            return Results.NoContent();
        })
         .RequireAuthorization("UserOrAdmin");

        g.MapDelete("/{id:guid}", async (Guid id, IMediator m, CancellationToken ct) =>
        {
            await m.Send(new DeleteBoardgameCommand(id), ct);
            return Results.NoContent();
        })
         .RequireAuthorization("AdminOnly");

        return app;
    }
}
