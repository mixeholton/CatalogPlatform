using Catalog.Application.Movies.Queries;
using Catalog.Domain.Movies;
using FluentAssertions;
using Xunit;

namespace Catalog.UnitTests.Integration;

public class MovieQueriesTests
{
    [Fact]
    public async Task GetMovies_filters_by_genre()
    {
        using var fx = new CatalogDbFixture();

        fx.Db.Movies.AddRange(
            Movie.Create("Arrival",   "Villeneuve", 2016, TimeSpan.FromMinutes(116), "Sci-Fi"),
            Movie.Create("Dune",      "Villeneuve", 2021, TimeSpan.FromMinutes(155), "Sci-Fi"),
            Movie.Create("Parasite",  "Bong",       2019, TimeSpan.FromMinutes(132), "Thriller")
        );
        await fx.Db.SaveChangesAsync();

        var handler = new GetMoviesHandler(fx.ReadOnly);
        var result = await handler.Handle(new GetMoviesQuery(Genre: "Sci-Fi"), CancellationToken.None);

        result.TotalCount.Should().Be(2);
        result.Items.Should().OnlyContain(m => m.Genre == "Sci-Fi");
    }

    [Fact]
    public async Task GetMovies_filters_by_year_range()
    {
        using var fx = new CatalogDbFixture();

        fx.Db.Movies.AddRange(
            Movie.Create("Old",  "Dir", 1999, TimeSpan.FromMinutes(120), "Drama"),
            Movie.Create("Mid",  "Dir", 2010, TimeSpan.FromMinutes(120), "Drama"),
            Movie.Create("New",  "Dir", 2023, TimeSpan.FromMinutes(120), "Drama")
        );
        await fx.Db.SaveChangesAsync();

        var handler = new GetMoviesHandler(fx.ReadOnly);
        var result = await handler.Handle(new GetMoviesQuery(YearFrom: 2005, YearTo: 2015), CancellationToken.None);

        result.Items.Should().ContainSingle(m => m.Title == "Mid");
    }

    [Fact]
    public async Task GetMovies_search_matches_title_and_director()
    {
        using var fx = new CatalogDbFixture();

        fx.Db.Movies.AddRange(
            Movie.Create("Arrival", "Denis Villeneuve", 2016, TimeSpan.FromMinutes(116), "Sci-Fi"),
            Movie.Create("Parasite", "Bong Joon-ho",    2019, TimeSpan.FromMinutes(132), "Thriller")
        );
        await fx.Db.SaveChangesAsync();

        var handler = new GetMoviesHandler(fx.ReadOnly);

        var byTitle    = await handler.Handle(new GetMoviesQuery(Search: "arrival"),    CancellationToken.None);
        var byDirector = await handler.Handle(new GetMoviesQuery(Search: "villeneuve"), CancellationToken.None);

        byTitle.Items.Should().ContainSingle(m => m.Title == "Arrival");
        byDirector.Items.Should().ContainSingle(m => m.Title == "Arrival");
    }

    [Fact]
    public async Task GetMovieGenres_returns_distinct_sorted()
    {
        using var fx = new CatalogDbFixture();

        fx.Db.Movies.AddRange(
            Movie.Create("A", "D", 2000, TimeSpan.FromMinutes(90), "Thriller"),
            Movie.Create("B", "D", 2000, TimeSpan.FromMinutes(90), "Comedy"),
            Movie.Create("C", "D", 2000, TimeSpan.FromMinutes(90), "Comedy"),
            Movie.Create("D", "D", 2000, TimeSpan.FromMinutes(90), "Drama")
        );
        await fx.Db.SaveChangesAsync();

        var handler = new GetMovieGenresHandler(fx.ReadOnly);
        var result = await handler.Handle(new GetMovieGenresQuery(), CancellationToken.None);

        result.Should().ContainInOrder("Comedy", "Drama", "Thriller");
        result.Should().HaveCount(3);
    }
}
