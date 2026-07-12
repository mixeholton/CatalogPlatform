using Catalog.Domain.Common;
using Catalog.Domain.Scrum;
using FluentAssertions;
using Xunit;

namespace Catalog.UnitTests.Domain.Scrum;

public class CommitLinkTests
{
    [Fact]
    public void Constructor_with_valid_input_sets_properties_and_trims_optional_fields()
    {
        var userId = Guid.NewGuid();
        var committedUtc = DateTime.UtcNow.AddDays(-1);

        var link = new CommitLink("a1b2c3d", "  Fix bug  ", "https://example.com/commit/a1b2c3d", "  Ada  ", committedUtc, userId);

        link.Id.Should().NotBeEmpty();
        link.Sha.Should().Be("a1b2c3d");
        link.Message.Should().Be("Fix bug");
        link.Url.Should().Be("https://example.com/commit/a1b2c3d");
        link.Author.Should().Be("Ada");
        link.CommittedUtc.Should().Be(committedUtc);
        link.AddedByUserId.Should().Be(userId);
    }

    [Fact]
    public void Constructor_normalizes_blank_optional_fields_to_null()
    {
        var link = new CommitLink("a1b2c3d", "   ", "   ", "   ", null, Guid.NewGuid());

        link.Message.Should().BeNull();
        link.Url.Should().BeNull();
        link.Author.Should().BeNull();
        link.CommittedUtc.Should().BeNull();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    [InlineData("abc123")]   // too short (6 chars)
    [InlineData("zzzzzzz")]  // not hex
    [InlineData("12345678901234567890123456789012345678901")] // 41 chars, too long
    public void Constructor_throws_for_invalid_sha(string? sha)
    {
        Action act = () => new CommitLink(sha!, null, null, null, null, Guid.NewGuid());

        act.Should().Throw<DomainException>().WithMessage("*Sha*");
    }

    [Fact]
    public void Constructor_throws_for_relative_url()
    {
        Action act = () => new CommitLink("a1b2c3d", null, "/not-absolute", null, null, Guid.NewGuid());

        act.Should().Throw<DomainException>().WithMessage("*Url*");
    }
}
