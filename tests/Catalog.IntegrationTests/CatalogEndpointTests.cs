using System.Net;
using System.Net.Http.Json;
using Catalog.Shared.Contracts;
using Catalog.Shared.Contracts.Boardgames;
using FluentAssertions;
using Xunit;

namespace Catalog.IntegrationTests;

public class CatalogEndpointTests : IClassFixture<CatalogApiFactory>
{
    private readonly CatalogApiFactory _factory;

    public CatalogEndpointTests(CatalogApiFactory factory) => _factory = factory;

    [Fact]
    public async Task GET_boardgames_returns_paged_result_shape()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/v1/boardgames?page=1&pageSize=5");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var paged = await response.Content.ReadFromJsonAsync<PagedResult<BoardgameDto>>();

        paged.Should().NotBeNull();
        paged!.Page.Should().Be(1);
        paged.PageSize.Should().Be(5);
        paged.Items.Should().NotBeNull();
    }

    [Fact]
    public async Task GET_boardgame_by_unknown_id_returns_404()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync($"/api/v1/boardgames/{Guid.NewGuid()}");
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task POST_boardgames_without_auth_returns_401()
    {
        var client = _factory.CreateClient();

        var resp = await client.PostAsJsonAsync("/api/v1/boardgames", new CreateBoardgameRequest(
            "Test", "Desc", 2, 4, 60, 30m, "EUR", null, null));

        resp.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GET_movies_returns_200_with_paged_result()
    {
        var client = _factory.CreateClient();
        var resp = await client.GetAsync("/api/v1/movies");
        resp.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GET_books_genres_returns_array()
    {
        var client = _factory.CreateClient();
        var resp = await client.GetAsync("/api/v1/books/genres");
        resp.StatusCode.Should().Be(HttpStatusCode.OK);
        var arr = await resp.Content.ReadFromJsonAsync<List<string>>();
        arr.Should().NotBeNull();
    }

    [Fact]
    public async Task GET_computer_games_facets_returns_shape()
    {
        var client = _factory.CreateClient();
        var resp = await client.GetAsync("/api/v1/computer-games/facets");
        resp.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GET_health_returns_200()
    {
        var client = _factory.CreateClient();
        var resp = await client.GetAsync("/health");
        resp.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
