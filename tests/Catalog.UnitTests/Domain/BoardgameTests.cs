using Catalog.Domain.Boardgames;
using Catalog.Domain.Boardgames.Events;
using Catalog.Domain.Common;
using Catalog.Domain.Common.ValueObjects;
using FluentAssertions;
using Xunit;

namespace Catalog.UnitTests.Domain;

public class BoardgameTests
{
    [Fact]
    public void Create_with_valid_input_returns_boardgame_and_raises_BoardgameCreated()
    {
        var bg = Boardgame.Create(
            "Catan",
            "Settle the island.",
            new PlayerRange(3, 4),
            TimeSpan.FromMinutes(75),
            Money.Eur(45m),
            "Klaus Teuber",
            "Kosmos");

        bg.Id.Should().NotBeEmpty();
        bg.Title.Should().Be("Catan");
        bg.Players.Min.Should().Be(3);
        bg.Players.Max.Should().Be(4);
        bg.Price.Amount.Should().Be(45m);
        bg.DomainEvents.Should().ContainSingle(e => e is BoardgameCreated);
    }

    [Fact]
    public void Create_trims_whitespace_in_title()
    {
        var bg = Boardgame.Create("  Azul  ", "", new PlayerRange(2, 4), TimeSpan.FromMinutes(40), Money.Eur(35m));
        bg.Title.Should().Be("Azul");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Create_throws_for_blank_title(string? title)
    {
        Action act = () => Boardgame.Create(title!, "", new PlayerRange(2, 4), TimeSpan.FromMinutes(60), Money.Eur(20m));
        act.Should().Throw<DomainException>().WithMessage("*Title*");
    }

    [Fact]
    public void Create_throws_for_zero_or_negative_play_time()
    {
        Action act = () => Boardgame.Create("X", "", new PlayerRange(2, 4), TimeSpan.Zero, Money.Eur(20m));
        act.Should().Throw<DomainException>().WithMessage("*Play time*");
    }

    [Fact]
    public void Reprice_updates_price_and_raises_BoardgameRepriced()
    {
        var bg = Boardgame.Create("X", "", new PlayerRange(2, 4), TimeSpan.FromMinutes(60), Money.Eur(40m));
        bg.ClearDomainEvents();

        bg.Reprice(Money.Eur(35m));

        bg.Price.Amount.Should().Be(35m);
        bg.DomainEvents.Should().ContainSingle(e => e is BoardgameRepriced);
    }

    [Fact]
    public void Reprice_to_same_amount_does_nothing()
    {
        var bg = Boardgame.Create("X", "", new PlayerRange(2, 4), TimeSpan.FromMinutes(60), Money.Eur(40m));
        bg.ClearDomainEvents();

        bg.Reprice(Money.Eur(40m));

        bg.DomainEvents.Should().BeEmpty();
    }
}
