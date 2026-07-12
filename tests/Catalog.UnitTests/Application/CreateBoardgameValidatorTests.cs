using Catalog.Application.Boardgames.Commands;
using FluentAssertions;
using Xunit;

namespace Catalog.UnitTests.Application;

public class CreateBoardgameValidatorTests
{
    private readonly CreateBoardgameValidator _validator = new();

    private static CreateBoardgameCommand Valid() =>
        new("Catan", "Settle.", 3, 4, 75, 45m, "EUR", "Teuber", "Kosmos");

    [Fact]
    public void Valid_command_passes()
    {
        var r = _validator.Validate(Valid());
        r.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Empty_title_fails()
    {
        var r = _validator.Validate(Valid() with { Title = "" });
        r.IsValid.Should().BeFalse();
    }

    [Fact]
    public void Max_below_min_fails()
    {
        var r = _validator.Validate(Valid() with { MinPlayers = 4, MaxPlayers = 2 });
        r.IsValid.Should().BeFalse();
    }

    [Fact]
    public void Negative_price_fails()
    {
        var r = _validator.Validate(Valid() with { Price = -5m });
        r.IsValid.Should().BeFalse();
    }

    [Fact]
    public void Wrong_length_currency_fails()
    {
        var r = _validator.Validate(Valid() with { Currency = "EURO" });
        r.IsValid.Should().BeFalse();
    }
}
