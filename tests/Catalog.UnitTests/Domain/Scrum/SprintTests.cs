using Catalog.Domain.Common;
using Catalog.Domain.Scrum;
using Catalog.Domain.Scrum.Events;
using FluentAssertions;
using Xunit;

namespace Catalog.UnitTests.Domain.Scrum;

public class SprintTests
{
    [Fact]
    public void Create_with_valid_input_returns_sprint_and_raises_SprintCreated()
    {
        var repoId = Guid.NewGuid();
        var start = DateTime.UtcNow.Date;
        var end = start.AddDays(14);

        var sprint = Sprint.Create(repoId, "Sprint 1", "Ship the timeline.", start, end);

        sprint.Id.Should().NotBeEmpty();
        sprint.RepositoryId.Should().Be(repoId);
        sprint.Name.Should().Be("Sprint 1");
        sprint.Goal.Should().Be("Ship the timeline.");
        sprint.StartDateUtc.Should().Be(start);
        sprint.EndDateUtc.Should().Be(end);
        sprint.DomainEvents.Should().ContainSingle(e => e is SprintCreated);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Create_throws_for_blank_name(string? name)
    {
        var start = DateTime.UtcNow.Date;

        Action act = () => Sprint.Create(Guid.NewGuid(), name!, "Goal", start, start.AddDays(1));

        act.Should().Throw<DomainException>().WithMessage("*Name*");
    }

    [Fact]
    public void Create_throws_when_end_date_not_after_start_date()
    {
        var start = DateTime.UtcNow.Date;

        Action act = () => Sprint.Create(Guid.NewGuid(), "Sprint 1", "Goal", start, start);

        act.Should().Throw<DomainException>().WithMessage("*End date*");
    }

    [Fact]
    public void Create_allows_arbitrarily_long_sprints()
    {
        var start = DateTime.UtcNow.Date;
        var end = start.AddDays(180);

        var sprint = Sprint.Create(Guid.NewGuid(), "Long sprint", "", start, end);

        sprint.EndDateUtc.Should().Be(end);
    }

    [Fact]
    public void UpdateDetails_updates_fields_and_raises_SprintUpdated()
    {
        var start = DateTime.UtcNow.Date;
        var sprint = Sprint.Create(Guid.NewGuid(), "Sprint 1", "Goal", start, start.AddDays(7));
        sprint.ClearDomainEvents();

        var newStart = start.AddDays(1);
        var newEnd = start.AddDays(10);
        sprint.UpdateDetails("Sprint 1 renamed", "New goal", newStart, newEnd);

        sprint.Name.Should().Be("Sprint 1 renamed");
        sprint.Goal.Should().Be("New goal");
        sprint.StartDateUtc.Should().Be(newStart);
        sprint.EndDateUtc.Should().Be(newEnd);
        sprint.UpdatedUtc.Should().NotBeNull();
        sprint.DomainEvents.Should().ContainSingle(e => e is SprintUpdated);
    }

    [Fact]
    public void UpdateDetails_throws_when_end_date_not_after_start_date()
    {
        var start = DateTime.UtcNow.Date;
        var sprint = Sprint.Create(Guid.NewGuid(), "Sprint 1", "Goal", start, start.AddDays(7));

        Action act = () => sprint.UpdateDetails("Sprint 1", "Goal", start, start.AddDays(-1));

        act.Should().Throw<DomainException>().WithMessage("*End date*");
    }
}
