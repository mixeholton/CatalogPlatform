using Catalog.Application.Scrum.Repositories.Commands;
using FluentAssertions;
using Xunit;

namespace Catalog.UnitTests.Application.Scrum;

public class CreateRepositoryValidatorTests
{
    private readonly CreateRepositoryValidator _validator = new();

    private static CreateRepositoryCommand Valid() =>
        new("Marketing Site", "marketing-site", "desc", Guid.NewGuid());

    [Fact]
    public void Valid_command_passes()
    {
        var r = _validator.Validate(Valid());
        r.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Empty_name_fails()
    {
        var r = _validator.Validate(Valid() with { Name = "" });
        r.IsValid.Should().BeFalse();
    }

    [Fact]
    public void Empty_key_fails()
    {
        var r = _validator.Validate(Valid() with { Key = "" });
        r.IsValid.Should().BeFalse();
    }

    [Theory]
    [InlineData("Has Spaces")]
    [InlineData("UPPERCASE")]
    [InlineData("under_score")]
    [InlineData("special!")]
    public void Invalid_key_format_fails(string key)
    {
        var r = _validator.Validate(Valid() with { Key = key });
        r.IsValid.Should().BeFalse();
    }

    [Fact]
    public void Key_too_long_fails()
    {
        var r = _validator.Validate(Valid() with { Key = new string('a', 51) });
        r.IsValid.Should().BeFalse();
    }
}
