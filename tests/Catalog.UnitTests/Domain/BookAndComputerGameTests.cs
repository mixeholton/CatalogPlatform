using Catalog.Domain.Books;
using Catalog.Domain.Common;
using Catalog.Domain.ComputerGames;
using FluentAssertions;
using Xunit;

namespace Catalog.UnitTests.Domain;

public class BookTests
{
    [Fact]
    public void Create_with_valid_input_succeeds()
    {
        var b = Book.Create("Dune", "Frank Herbert", "Sci-Fi", "978-0441172719", 1965, 412);

        b.Title.Should().Be("Dune");
        b.Author.Should().Be("Frank Herbert");
        b.Isbn.Should().Be("978-0441172719");
        b.PublishedYear.Should().Be(1965);
    }

    [Fact]
    public void Create_defaults_blank_genre_to_uncategorized()
    {
        var b = Book.Create("X", "Y", null!);
        b.Genre.Should().Be("Uncategorized");
    }

    [Fact]
    public void Create_throws_for_blank_title()
    {
        Action act = () => Book.Create("", "Author", "Genre");
        act.Should().Throw<DomainException>().WithMessage("*Title*");
    }

    [Fact]
    public void Create_throws_for_blank_author()
    {
        Action act = () => Book.Create("Title", "", "Genre");
        act.Should().Throw<DomainException>().WithMessage("*Author*");
    }

    [Fact]
    public void Update_changes_fields_and_marks_UpdatedUtc()
    {
        var b = Book.Create("X", "Y", "Z");
        var before = DateTime.UtcNow.AddSeconds(-1);

        b.Update("X2", "Y2", "Z2", "1234", 2000, 300, "desc");

        b.Title.Should().Be("X2");
        b.UpdatedUtc.Should().BeAfter(before);
    }
}

public class ComputerGameTests
{
    [Fact]
    public void Create_with_valid_input_succeeds()
    {
        var g = ComputerGame.Create("Hades", "Supergiant", "PC", 2020, "Roguelike");

        g.Title.Should().Be("Hades");
        g.Studio.Should().Be("Supergiant");
        g.Platform.Should().Be("PC");
        g.Genre.Should().Be("Roguelike");
    }

    [Theory]
    [InlineData("", "Studio", "PC")]
    [InlineData("Title", "", "PC")]
    [InlineData("Title", "Studio", "")]
    public void Create_throws_for_required_blanks(string title, string studio, string platform)
    {
        Action act = () => ComputerGame.Create(title, studio, platform, 2020);
        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Update_changes_fields()
    {
        var g = ComputerGame.Create("X", "S", "PC", 2020);
        g.Update("Y", "S2", "Mac", 2021, "Action", "desc");

        g.Title.Should().Be("Y");
        g.Platform.Should().Be("Mac");
        g.Genre.Should().Be("Action");
    }
}
