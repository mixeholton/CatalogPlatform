using Catalog.Domain.Common;
using Catalog.Domain.Movies;
using FluentAssertions;
using Xunit;

namespace Catalog.UnitTests.Domain;

public class MovieTests
{
    [Fact]
    public void Create_with_valid_input_succeeds()
    {
        var m = Movie.Create("Arrival", "Denis Villeneuve", 2016, TimeSpan.FromMinutes(116), "Sci-Fi", "Linguist makes first contact.");

        m.Id.Should().NotBeEmpty();
        m.Title.Should().Be("Arrival");
        m.ReleaseYear.Should().Be(2016);
        m.Runtime.Should().Be(TimeSpan.FromMinutes(116));
    }

    [Fact]
    public void Create_with_optional_image_and_rating_persists_them()
    {
        var m = Movie.Create("Test", "Director", 2020, TimeSpan.FromMinutes(90), "Drama",
            imageUrl: "https://example.com/poster.jpg",
            rating: 7.8,
            externalId: "tmdb-123",
            externalSource: "TMDb");

        m.ImageUrl.Should().Be("https://example.com/poster.jpg");
        m.Rating.Should().Be(7.8);
        m.ExternalId.Should().Be("tmdb-123");
        m.ExternalSource.Should().Be("TMDb");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Create_throws_for_blank_title(string? title)
    {
        Action act = () => Movie.Create(title!, "Dir", 2020, TimeSpan.FromMinutes(90), "Drama");
        act.Should().Throw<DomainException>().WithMessage("*Title*");
    }

    [Fact]
    public void Create_throws_for_blank_director()
    {
        Action act = () => Movie.Create("X", "", 2020, TimeSpan.FromMinutes(90), "Drama");
        act.Should().Throw<DomainException>().WithMessage("*Director*");
    }

    [Theory]
    [InlineData(1700)]
    [InlineData(1887)]
    [InlineData(2200)]
    public void Create_throws_for_out_of_range_year(int year)
    {
        Action act = () => Movie.Create("X", "Dir", year, TimeSpan.FromMinutes(90), "Drama");
        act.Should().Throw<DomainException>().WithMessage("*year*");
    }

    [Fact]
    public void Create_throws_for_zero_runtime()
    {
        Action act = () => Movie.Create("X", "Dir", 2020, TimeSpan.Zero, "Drama");
        act.Should().Throw<DomainException>().WithMessage("*Runtime*");
    }

    [Fact]
    public void Update_changes_mutable_fields_and_sets_UpdatedUtc()
    {
        var m = Movie.Create("Original", "Dir", 2020, TimeSpan.FromMinutes(90), "Drama");
        var before = DateTime.UtcNow.AddSeconds(-1);

        m.Update("New title", "New director", 2021, TimeSpan.FromMinutes(100), "Comedy", "Now funny.");

        m.Title.Should().Be("New title");
        m.Director.Should().Be("New director");
        m.UpdatedUtc.Should().BeAfter(before);
    }
}
