using Catalog.Application.Movies.Queries;
using MediatR;

namespace Catalog.Api.Endpoints;

public static class MovieEndpoints
{
    public static IEndpointRouteBuilder MapMovies(this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/api/v1/movies").WithTags("Movies").AllowAnonymous();

        g.MapGet("/", async (
            IMediator m,
            int page = 1, int pageSize = 24,
            string? search = null,
            string? genre = null,
            int? yearFrom = null, int? yearTo = null,
            string? sort = null,
            CancellationToken ct = default) =>
                Results.Ok(await m.Send(new GetMoviesQuery(page, pageSize, search, genre, yearFrom, yearTo, sort), ct)));

        g.MapGet("/{id:guid}", async (Guid id, IMediator m, CancellationToken ct) =>
            await m.Send(new GetMovieByIdQuery(id), ct) is { } dto
                ? Results.Ok(dto) : Results.NotFound());

        g.MapGet("/genres", async (IMediator m, CancellationToken ct) =>
            Results.Ok(await m.Send(new GetMovieGenresQuery(), ct)));

        return app;
    }
}
