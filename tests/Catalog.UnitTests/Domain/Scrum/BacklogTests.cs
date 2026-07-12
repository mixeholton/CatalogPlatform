using Catalog.Domain.Common;
using Catalog.Domain.Scrum;
using Catalog.Domain.Scrum.Events;
using FluentAssertions;
using Xunit;

namespace Catalog.UnitTests.Domain.Scrum;

public class BacklogTests
{
    [Fact]
    public void Create_with_valid_input_returns_backlog_and_raises_BacklogCreated()
    {
        var repositoryId = Guid.NewGuid();

        var backlog = Backlog.Create(repositoryId, "  Product Backlog  ", "  Top priorities  ");

        backlog.Id.Should().NotBeEmpty();
        backlog.RepositoryId.Should().Be(repositoryId);
        backlog.Name.Should().Be("Product Backlog");
        backlog.Description.Should().Be("Top priorities");
        backlog.DomainEvents.Should().ContainSingle(e => e is BacklogCreated);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Create_throws_for_blank_name(string? name)
    {
        Action act = () => Backlog.Create(Guid.NewGuid(), name!, "");
        act.Should().Throw<DomainException>().WithMessage("*Name*");
    }

    [Fact]
    public void UpdateDetails_updates_name_and_description()
    {
        var backlog = Backlog.Create(Guid.NewGuid(), "Name", "desc");

        backlog.UpdateDetails("New Name", "New description");

        backlog.Name.Should().Be("New Name");
        backlog.Description.Should().Be("New description");
    }

    [Fact]
    public void UpdateDetails_throws_for_blank_name()
    {
        var backlog = Backlog.Create(Guid.NewGuid(), "Name", "desc");

        Action act = () => backlog.UpdateDetails("", "desc");

        act.Should().Throw<DomainException>().WithMessage("*Name*");
    }
}
