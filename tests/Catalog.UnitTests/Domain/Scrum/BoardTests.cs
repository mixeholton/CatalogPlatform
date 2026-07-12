using Catalog.Domain.Common;
using Catalog.Domain.Scrum;
using Catalog.Domain.Scrum.Events;
using FluentAssertions;
using Xunit;

namespace Catalog.UnitTests.Domain.Scrum;

public class BoardTests
{
    private static List<BoardColumn> DefaultColumns() => new()
    {
        new BoardColumn("todo", "To Do", 0),
        new BoardColumn("in-progress", "In Progress", 1, 3),
        new BoardColumn("done", "Done", 2)
    };

    [Fact]
    public void Create_with_valid_input_returns_board_and_raises_BoardCreated()
    {
        var repositoryId = Guid.NewGuid();

        var board = Board.Create(repositoryId, "Sprint Board", "desc", DefaultColumns());

        board.Id.Should().NotBeEmpty();
        board.RepositoryId.Should().Be(repositoryId);
        board.Name.Should().Be("Sprint Board");
        board.Columns.Should().HaveCount(3);
        board.DomainEvents.Should().ContainSingle(e => e is BoardCreated);
    }

    [Fact]
    public void Create_throws_when_no_columns_provided()
    {
        Action act = () => Board.Create(Guid.NewGuid(), "Board", "", new List<BoardColumn>());

        act.Should().Throw<DomainException>().WithMessage("*column*");
    }

    [Fact]
    public void Create_throws_for_duplicate_column_keys_case_insensitive()
    {
        var columns = new List<BoardColumn>
        {
            new("todo", "To Do", 0),
            new("TODO", "Also To Do", 1)
        };

        Action act = () => Board.Create(Guid.NewGuid(), "Board", "", columns);

        act.Should().Throw<DomainException>().WithMessage("*Duplicate column key*");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Create_throws_for_blank_name(string? name)
    {
        Action act = () => Board.Create(Guid.NewGuid(), name!, "", DefaultColumns());
        act.Should().Throw<DomainException>().WithMessage("*Name*");
    }

    [Fact]
    public void HasColumn_is_case_insensitive()
    {
        var board = Board.Create(Guid.NewGuid(), "Board", "", DefaultColumns());

        board.HasColumn("TODO").Should().BeTrue();
        board.HasColumn("missing").Should().BeFalse();
    }

    [Fact]
    public void ReplaceColumns_replaces_existing_columns()
    {
        var board = Board.Create(Guid.NewGuid(), "Board", "", DefaultColumns());

        var newColumns = new List<BoardColumn> { new("backlog", "Backlog", 0) };
        board.ReplaceColumns(newColumns);

        board.Columns.Should().HaveCount(1);
        board.HasColumn("backlog").Should().BeTrue();
        board.HasColumn("todo").Should().BeFalse();
    }

    [Fact]
    public void ReplaceColumns_throws_for_duplicate_keys()
    {
        var board = Board.Create(Guid.NewGuid(), "Board", "", DefaultColumns());

        var newColumns = new List<BoardColumn>
        {
            new("a", "A", 0),
            new("a", "A2", 1)
        };

        Action act = () => board.ReplaceColumns(newColumns);

        act.Should().Throw<DomainException>().WithMessage("*Duplicate column key*");
    }

    [Fact]
    public void ReplaceColumns_throws_when_empty()
    {
        var board = Board.Create(Guid.NewGuid(), "Board", "", DefaultColumns());

        Action act = () => board.ReplaceColumns(new List<BoardColumn>());

        act.Should().Throw<DomainException>().WithMessage("*column*");
    }
}
