namespace Catalog.Api.Endpoints.Scrum;

public static class ScrumEndpoints
{
    public static IEndpointRouteBuilder MapScrum(this IEndpointRouteBuilder app)
    {
        app.MapScrumRepositories();
        app.MapScrumBacklogs();
        app.MapScrumBoards();
        app.MapScrumWorkItems();
        app.MapScrumSprints();
        return app;
    }
}
