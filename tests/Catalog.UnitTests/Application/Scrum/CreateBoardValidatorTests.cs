using Catalog.Application.Scrum.Boards.Commands;
using Catalog.Shared.Contracts.Scrum;
using FluentAssertions;
using Xunit;

namespace Catalog.UnitTests.Application.Scrum;

public class CreateBoardValidatorTests
{
    private readonly CreateBoardValidator _validator = new();

    private static List<BoardColumnDto> DefaultColumns() => new()
    {
        new BoardColumnDto("todo", "To Do", 0, null),
        new BoardColumnDto("done", "Done", 1, null)
    };

    private static CreateBoardCommand Valid() =>
        new(Guid.NewGuid(), "Sprint Board", "desc", DefaultColumns(), Guid.NewGuid(), Array.Empty<string>());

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
    public void Empty_columns_fails()
    {
        var r = _validator.Validate(Valid() with { Columns = new List<BoardColumnDto>() });
        r.IsValid.Should().BeFalse();
    }

    [Fact]
    public void Negative_wip_limit_fails()
    {
        var columns = new List<BoardColumnDto>
        {
            new("todo", "To Do", 0, -1)
        };

        var r = _validator.Validate(Valid() with { Columns = columns });

        r.IsValid.Should().BeFalse();
    }

    [Fact]
    public void Empty_column_key_fails()
    {
        var columns = new List<BoardColumnDto>
        {
            new("", "To Do", 0, null)
        };

        var r = _validator.Validate(Valid() with { Columns = columns });

        r.IsValid.Should().BeFalse();
    }
}
