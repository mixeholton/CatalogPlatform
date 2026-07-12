using Catalog.Application.Books.Queries;
using MediatR;

namespace Catalog.Api.Endpoints;

public static class BookEndpoints
{
    public static IEndpointRouteBuilder MapBooks(this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/api/v1/books").WithTags("Books").AllowAnonymous();

        g.MapGet("/", async (
            IMediator m,
            int page = 1, int pageSize = 24,
            string? search = null,
            string? genre = null,
            int? yearFrom = null, int? yearTo = null,
            string? sort = null,
            CancellationToken ct = default) =>
                Results.Ok(await m.Send(new GetBooksQuery(page, pageSize, search, genre, yearFrom, yearTo, sort), ct)));

        g.MapGet("/{id:guid}", async (Guid id, IMediator m, CancellationToken ct) =>
            await m.Send(new GetBookByIdQuery(id), ct) is { } dto
                ? Results.Ok(dto) : Results.NotFound());

        g.MapGet("/genres", async (IMediator m, CancellationToken ct) =>
            Results.Ok(await m.Send(new GetBookGenresQuery(), ct)));

        return app;
    }
}
