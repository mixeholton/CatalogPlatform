using Catalog.Application.Books.Queries;
using Catalog.Application.ComputerGames.Queries;
using Catalog.Domain.Books;
using Catalog.Domain.ComputerGames;
using FluentAssertions;
using Xunit;

namespace Catalog.UnitTests.Integration;

public class BookQueriesTests
{
    [Fact]
    public async Task GetBooks_filters_by_genre_and_search()
    {
        using var fx = new CatalogDbFixture();
        fx.Db.Books.AddRange(
            Book.Create("Dune", "Frank Herbert", "Sci-Fi", publishedYear: 1965),
            Book.Create("Hyperion", "Dan Simmons", "Sci-Fi", publishedYear: 1989),
            Book.Create("The Hobbit", "Tolkien", "Fantasy", publishedYear: 1937)
        );
        await fx.Db.SaveChangesAsync();

        var handler = new GetBooksHandler(fx.ReadOnly);

        var scifi = await handler.Handle(new GetBooksQuery(Genre: "Sci-Fi"), CancellationToken.None);
        scifi.TotalCount.Should().Be(2);

        var byAuthor = await handler.Handle(new GetBooksQuery(Search: "tolkien"), CancellationToken.None);
        byAuthor.Items.Should().ContainSingle(b => b.Title == "The Hobbit");
    }

    [Fact]
    public async Task GetBookById_returns_full_dto()
    {
        using var fx = new CatalogDbFixture();
        var b = Book.Create("Dune", "Frank Herbert", "Sci-Fi", "9780441172719", 1965, 412, "Spice.");
        fx.Db.Books.Add(b);
        await fx.Db.SaveChangesAsync();

        var handler = new GetBookByIdHandler(fx.ReadOnly);
        var result = await handler.Handle(new GetBookByIdQuery(b.Id), CancellationToken.None);

        result.Should().NotBeNull();
        result!.Pages.Should().Be(412);
        result.Isbn.Should().Be("9780441172719");
    }
}

public class ComputerGameQueriesTests
{
    [Fact]
    public async Task GetComputerGames_filters_by_platform()
    {
        using var fx = new CatalogDbFixture();
        fx.Db.ComputerGames.AddRange(
            ComputerGame.Create("Hades",          "Supergiant", "PC",     2020, "Roguelike"),
            ComputerGame.Create("Breath of Wild", "Nintendo",   "Switch", 2017, "Adventure"),
            ComputerGame.Create("Stardew Valley", "ConcernedApe","PC",    2016, "Simulation")
        );
        await fx.Db.SaveChangesAsync();

        var handler = new GetComputerGamesHandler(fx.ReadOnly);
        var result = await handler.Handle(new GetComputerGamesQuery(Platform: "PC"), CancellationToken.None);

        result.TotalCount.Should().Be(2);
        result.Items.Should().OnlyContain(g => g.Platform == "PC");
    }

    [Fact]
    public async Task GetComputerGameFacets_returns_distinct_sorted_lists()
    {
        using var fx = new CatalogDbFixture();
        fx.Db.ComputerGames.AddRange(
            ComputerGame.Create("A", "S", "PC",     2020, "Roguelike"),
            ComputerGame.Create("B", "S", "PC",     2020, "Roguelike"),
            ComputerGame.Create("C", "S", "Switch", 2020, "Adventure"),
            ComputerGame.Create("D", "S", "Xbox",   2020, null)  // null genre — should be excluded
        );
        await fx.Db.SaveChangesAsync();

        var handler = new GetComputerGameFacetsHandler(fx.ReadOnly);
        var result = await handler.Handle(new GetComputerGameFacetsQuery(), CancellationToken.None);

        result.Genres.Should().ContainInOrder("Adventure", "Roguelike");
        result.Genres.Should().HaveCount(2);
        result.Platforms.Should().ContainInOrder("PC", "Switch", "Xbox");
    }
}
