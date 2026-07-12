using Catalog.Application.ComputerGames.Queries;
using MediatR;

namespace Catalog.Api.Endpoints;

public static class ComputerGameEndpoints
{
    public static IEndpointRouteBuilder MapComputerGames(this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/api/v1/computer-games").WithTags("Computer Games").AllowAnonymous();

        g.MapGet("/", async (
            IMediator m,
            int page = 1, int pageSize = 24,
            string? search = null,
            string? genre = null,
            string? platform = null,
            int? yearFrom = null, int? yearTo = null,
            string? sort = null,
            CancellationToken ct = default) =>
                Results.Ok(await m.Send(new GetComputerGamesQuery(page, pageSize, search, genre, platform, yearFrom, yearTo, sort), ct)));

        g.MapGet("/{id:guid}", async (Guid id, IMediator m, CancellationToken ct) =>
            await m.Send(new GetComputerGameByIdQuery(id), ct) is { } dto
                ? Results.Ok(dto) : Results.NotFound());

        g.MapGet("/facets", async (IMediator m, CancellationToken ct) =>
            Results.Ok(await m.Send(new GetComputerGameFacetsQuery(), ct)));

        return app;
    }
}
