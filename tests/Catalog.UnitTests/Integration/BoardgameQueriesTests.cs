using Catalog.Application.Boardgames.Queries;
using Catalog.Domain.Boardgames;
using Catalog.Domain.Common.ValueObjects;
using FluentAssertions;
using Xunit;

namespace Catalog.UnitTests.Integration;

public class BoardgameQueriesTests
{
    [Fact]
    public async Task GetBoardgames_returns_paged_results_ordered_by_title()
    {
        using var fx = new CatalogDbFixture();

        fx.Db.Boardgames.AddRange(
            Boardgame.Create("Zeta", "z", new PlayerRange(2, 4), TimeSpan.FromMinutes(60), Money.Eur(20m)),
            Boardgame.Create("Alpha", "a", new PlayerRange(2, 4), TimeSpan.FromMinutes(60), Money.Eur(20m)),
            Boardgame.Create("Mu",    "m", new PlayerRange(2, 4), TimeSpan.FromMinutes(60), Money.Eur(20m))
        );
        await fx.Db.SaveChangesAsync();

        var handler = new GetBoardgamesHandler(fx.ReadOnly);
        var result = await handler.Handle(new GetBoardgamesQuery(), CancellationToken.None);

        result.TotalCount.Should().Be(3);
        result.Items.Select(i => i.Title).Should().ContainInOrder("Alpha", "Mu", "Zeta");
    }

    [Fact]
    public async Task GetBoardgames_filters_by_search_across_title_designer_publisher()
    {
        using var fx = new CatalogDbFixture();

        fx.Db.Boardgames.AddRange(
            Boardgame.Create("Wingspan", "birds", new PlayerRange(1, 5), TimeSpan.FromMinutes(70), Money.Eur(50m), designer: "Elizabeth Hargrave"),
            Boardgame.Create("Catan", "trade", new PlayerRange(3, 4), TimeSpan.FromMinutes(75), Money.Eur(40m), designer: "Klaus Teuber", publisher: "Kosmos"),
            Boardgame.Create("Azul", "tiles", new PlayerRange(2, 4), TimeSpan.FromMinutes(40), Money.Eur(30m), designer: "Michael Kiesling")
        );
        await fx.Db.SaveChangesAsync();

        var handler = new GetBoardgamesHandler(fx.ReadOnly);

        var byTitle = await handler.Handle(new GetBoardgamesQuery(Search: "azul"), CancellationToken.None);
        byTitle.Items.Should().ContainSingle(b => b.Title == "Azul");

        var byDesigner = await handler.Handle(new GetBoardgamesQuery(Search: "teuber"), CancellationToken.None);
        byDesigner.Items.Should().ContainSingle(b => b.Title == "Catan");

        var byPublisher = await handler.Handle(new GetBoardgamesQuery(Search: "kosmos"), CancellationToken.None);
        byPublisher.Items.Should().ContainSingle(b => b.Title == "Catan");
    }

    [Fact]
    public async Task GetBoardgames_filters_by_player_count()
    {
        using var fx = new CatalogDbFixture();
        fx.Db.Boardgames.AddRange(
            Boardgame.Create("Solo",  "x", new PlayerRange(1, 1), TimeSpan.FromMinutes(30), Money.Eur(10m)),
            Boardgame.Create("Duo",   "x", new PlayerRange(2, 2), TimeSpan.FromMinutes(30), Money.Eur(10m)),
            Boardgame.Create("Crowd", "x", new PlayerRange(3, 6), TimeSpan.FromMinutes(30), Money.Eur(10m))
        );
        await fx.Db.SaveChangesAsync();

        var handler = new GetBoardgamesHandler(fx.ReadOnly);
        var result = await handler.Handle(new GetBoardgamesQuery(MinPlayers: 4), CancellationToken.None);

        result.Items.Should().ContainSingle(b => b.Title == "Crowd");
    }

    [Fact]
    public async Task GetBoardgames_pagination_works()
    {
        using var fx = new CatalogDbFixture();

        for (int i = 0; i < 30; i++)
        {
            fx.Db.Boardgames.Add(Boardgame.Create(
                $"Game {i:D2}", "x",
                new PlayerRange(2, 4), TimeSpan.FromMinutes(60), Money.Eur(20m)));
        }
        await fx.Db.SaveChangesAsync();

        var handler = new GetBoardgamesHandler(fx.ReadOnly);

        var page1 = await handler.Handle(new GetBoardgamesQuery(Page: 1, PageSize: 10), CancellationToken.None);
        var page3 = await handler.Handle(new GetBoardgamesQuery(Page: 3, PageSize: 10), CancellationToken.None);

        page1.Items.Should().HaveCount(10);
        page1.TotalCount.Should().Be(30);
        page1.TotalPages.Should().Be(3);
        page3.Items.Should().HaveCount(10);
        page3.HasNext.Should().BeFalse();
        page1.Items.Should().NotIntersectWith(page3.Items.Select(i => i.Id).Select(id => page1.Items.FirstOrDefault(p => p.Id == id)!).Where(p => p is not null));
    }

    [Fact]
    public async Task GetBoardgames_sort_by_rating_orders_highest_first()
    {
        using var fx = new CatalogDbFixture();
        fx.Db.Boardgames.AddRange(
            Boardgame.Create("Low",    "x", new PlayerRange(2, 4), TimeSpan.FromMinutes(60), Money.Eur(20m), rating: 5.0),
            Boardgame.Create("High",   "x", new PlayerRange(2, 4), TimeSpan.FromMinutes(60), Money.Eur(20m), rating: 9.5),
            Boardgame.Create("Medium", "x", new PlayerRange(2, 4), TimeSpan.FromMinutes(60), Money.Eur(20m), rating: 7.0)
        );
        await fx.Db.SaveChangesAsync();

        var handler = new GetBoardgamesHandler(fx.ReadOnly);
        var result = await handler.Handle(new GetBoardgamesQuery(Sort: "rating"), CancellationToken.None);

        result.Items.Select(b => b.Title).Should().ContainInOrder("High", "Medium", "Low");
    }

    [Fact]
    public async Task GetBoardgameById_returns_null_when_missing()
    {
        using var fx = new CatalogDbFixture();
        var handler = new GetBoardgameByIdHandler(fx.ReadOnly);

        var result = await handler.Handle(new GetBoardgameByIdQuery(Guid.NewGuid()), CancellationToken.None);

        result.Should().BeNull();
    }

    [Fact]
    public async Task GetBoardgameById_returns_full_dto_when_found()
    {
        using var fx = new CatalogDbFixture();
        var bg = Boardgame.Create("Catan", "Trade.", new PlayerRange(3, 4), TimeSpan.FromMinutes(75), Money.Eur(45m), "Teuber", "Kosmos", 1995);
        fx.Db.Boardgames.Add(bg);
        await fx.Db.SaveChangesAsync();

        var handler = new GetBoardgameByIdHandler(fx.ReadOnly);
        var result = await handler.Handle(new GetBoardgameByIdQuery(bg.Id), CancellationToken.None);

        result.Should().NotBeNull();
        result!.Title.Should().Be("Catan");
        result.MinPlayers.Should().Be(3);
        result.MaxPlayers.Should().Be(4);
        result.YearPublished.Should().Be(1995);
        result.Designer.Should().Be("Teuber");
    }
}
