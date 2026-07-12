using Catalog.Application.CatalogVerticalNames.Queries;
using MediatR;

namespace Catalog.Api.Endpoints;

public static class CatalogVerticalNameEndpoints
{
    public static IEndpointRouteBuilder MapCatalogVerticalPlural(this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/api/v1/catalog-vertical-route").WithTags("CatalogVerticalPlural").AllowAnonymous();

        g.MapGet("/", async (
            IMediator m,
            int page = 1, int pageSize = 24,
            string? search = null,
            string? genre = null,
            int? yearFrom = null, int? yearTo = null,
            string? sort = null,
            CancellationToken ct = default) =>
                Results.Ok(await m.Send(new GetCatalogVerticalPluralQuery(
                    page, pageSize, search, genre, yearFrom, yearTo, sort), ct)));

        g.MapGet("/{id:guid}", async (Guid id, IMediator m, CancellationToken ct) =>
            await m.Send(new GetCatalogVerticalNameByIdQuery(id), ct) is { } dto
                ? Results.Ok(dto) : Results.NotFound());

        g.MapGet("/genres", async (IMediator m, CancellationToken ct) =>
            Results.Ok(await m.Send(new GetCatalogVerticalNameGenresQuery(), ct)));

        return app;
    }
}
