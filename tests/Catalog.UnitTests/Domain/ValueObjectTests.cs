using Catalog.Domain.Common;
using Catalog.Domain.Common.ValueObjects;
using FluentAssertions;
using Xunit;

namespace Catalog.UnitTests.Domain;

public class MoneyTests
{
    [Fact]
    public void Eur_factory_sets_currency()
    {
        var m = Money.Eur(50m);
        m.Amount.Should().Be(50m);
        m.Currency.Should().Be("EUR");
    }

    [Fact]
    public void Negative_amount_throws()
    {
        Action act = () => new Money(-1m, "EUR");
        act.Should().Throw<DomainException>();
    }

    [Theory]
    [InlineData("")]
    [InlineData("EU")]
    [InlineData("EURO")]
    public void Invalid_currency_codes_throw(string code)
    {
        Action act = () => new Money(10m, code);
        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Currency_is_normalized_to_upper()
    {
        var m = new Money(10m, "eur");
        m.Currency.Should().Be("EUR");
    }
}

public class PlayerRangeTests
{
    [Fact]
    public void Valid_range_constructs()
    {
        var r = new PlayerRange(2, 6);
        r.Min.Should().Be(2);
        r.Max.Should().Be(6);
    }

    [Fact]
    public void Includes_returns_true_inside_range()
    {
        var r = new PlayerRange(2, 4);
        r.Includes(3).Should().BeTrue();
        r.Includes(5).Should().BeFalse();
        r.Includes(1).Should().BeFalse();
    }

    [Fact]
    public void Min_below_one_throws()
    {
        Action act = () => new PlayerRange(0, 4);
        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Max_below_min_throws()
    {
        Action act = () => new PlayerRange(4, 2);
        act.Should().Throw<DomainException>();
    }
}
