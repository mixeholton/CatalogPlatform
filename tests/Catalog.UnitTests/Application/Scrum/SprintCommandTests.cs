using Catalog.Application.Common;
using Catalog.Application.Scrum.Sprints.Commands;
using Catalog.Domain.Common;
using Catalog.Domain.Scrum;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Catalog.UnitTests.Application.Scrum;

public class CreateSprintHandlerTests
{
    private readonly IProjectRepositoryStore _repos = Substitute.For<IProjectRepositoryStore>();
    private readonly ISprintRepository _sprints = Substitute.For<ISprintRepository>();
    private readonly IUnitOfWork _uow = Substitute.For<IUnitOfWork>();

    [Fact]
    public async Task Handle_creates_sprint_when_owner()
    {
        var ownerId = Guid.NewGuid();
        var repo = ProjectRepository.Create("Repo", "repo", "", ownerId);
        var start = DateTime.UtcNow.Date;
        var end = start.AddDays(14);

        _repos.GetByIdAsync(repo.Id, Arg.Any<CancellationToken>()).Returns(repo);

        var sut = new CreateSprintHandler(_repos, _sprints, _uow);
        var cmd = new CreateSprintCommand(repo.Id, "Sprint 1", "Goal", start, end, ownerId, Array.Empty<string>());

        var id = await sut.Handle(cmd, CancellationToken.None);

        id.Should().NotBeEmpty();
        await _sprints.Received(1).AddAsync(Arg.Is<Sprint>(s => s.Id == id && s.Name == "Sprint 1"), Arg.Any<CancellationToken>());
        await _uow.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_throws_UnauthorizedAccessException_for_non_owner_non_admin()
    {
        var repo = ProjectRepository.Create("Repo", "repo", "", Guid.NewGuid());
        var start = DateTime.UtcNow.Date;

        _repos.GetByIdAsync(repo.Id, Arg.Any<CancellationToken>()).Returns(repo);

        var sut = new CreateSprintHandler(_repos, _sprints, _uow);
        var cmd = new CreateSprintCommand(repo.Id, "Sprint 1", "Goal", start, start.AddDays(7), Guid.NewGuid(), new[] { "User" });

        Func<Task> act = async () => await sut.Handle(cmd, CancellationToken.None);

        await act.Should().ThrowAsync<UnauthorizedAccessException>();
        await _uow.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_throws_DomainException_for_invalid_dates()
    {
        var ownerId = Guid.NewGuid();
        var repo = ProjectRepository.Create("Repo", "repo", "", ownerId);
        var start = DateTime.UtcNow.Date;

        _repos.GetByIdAsync(repo.Id, Arg.Any<CancellationToken>()).Returns(repo);

        var sut = new CreateSprintHandler(_repos, _sprints, _uow);
        var cmd = new CreateSprintCommand(repo.Id, "Sprint 1", "Goal", start, start, ownerId, Array.Empty<string>());

        Func<Task> act = async () => await sut.Handle(cmd, CancellationToken.None);

        await act.Should().ThrowAsync<DomainException>().WithMessage("*End date*");
    }
}

public class UpdateSprintHandlerTests
{
    private readonly IProjectRepositoryStore _repos = Substitute.For<IProjectRepositoryStore>();
    private readonly ISprintRepository _sprints = Substitute.For<ISprintRepository>();
    private readonly IUnitOfWork _uow = Substitute.For<IUnitOfWork>();

    [Fact]
    public async Task Handle_updates_sprint_when_owner()
    {
        var ownerId = Guid.NewGuid();
        var repo = ProjectRepository.Create("Repo", "repo", "", ownerId);
        var start = DateTime.UtcNow.Date;
        var sprint = Sprint.Create(repo.Id, "Sprint 1", "Goal", start, start.AddDays(7));

        _sprints.GetByIdAsync(sprint.Id, Arg.Any<CancellationToken>()).Returns(sprint);
        _repos.GetByIdAsync(repo.Id, Arg.Any<CancellationToken>()).Returns(repo);

        var sut = new UpdateSprintHandler(_sprints, _repos, _uow);
        var newStart = start.AddDays(1);
        var newEnd = start.AddDays(10);
        var cmd = new UpdateSprintCommand(sprint.Id, "Sprint 1 renamed", "New goal", newStart, newEnd, ownerId, Array.Empty<string>());

        await sut.Handle(cmd, CancellationToken.None);

        sprint.Name.Should().Be("Sprint 1 renamed");
        sprint.StartDateUtc.Should().Be(newStart);
        sprint.EndDateUtc.Should().Be(newEnd);
        _sprints.Received(1).Update(sprint);
        await _uow.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_throws_UnauthorizedAccessException_for_non_owner_non_admin()
    {
        var repo = ProjectRepository.Create("Repo", "repo", "", Guid.NewGuid());
        var start = DateTime.UtcNow.Date;
        var sprint = Sprint.Create(repo.Id, "Sprint 1", "Goal", start, start.AddDays(7));

        _sprints.GetByIdAsync(sprint.Id, Arg.Any<CancellationToken>()).Returns(sprint);
        _repos.GetByIdAsync(repo.Id, Arg.Any<CancellationToken>()).Returns(repo);

        var sut = new UpdateSprintHandler(_sprints, _repos, _uow);
        var cmd = new UpdateSprintCommand(sprint.Id, "Sprint 1", "Goal", start, start.AddDays(7), Guid.NewGuid(), new[] { "User" });

        Func<Task> act = async () => await sut.Handle(cmd, CancellationToken.None);

        await act.Should().ThrowAsync<UnauthorizedAccessException>();
        await _uow.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_throws_DomainException_for_invalid_dates()
    {
        var ownerId = Guid.NewGuid();
        var repo = ProjectRepository.Create("Repo", "repo", "", ownerId);
        var start = DateTime.UtcNow.Date;
        var sprint = Sprint.Create(repo.Id, "Sprint 1", "Goal", start, start.AddDays(7));

        _sprints.GetByIdAsync(sprint.Id, Arg.Any<CancellationToken>()).Returns(sprint);
        _repos.GetByIdAsync(repo.Id, Arg.Any<CancellationToken>()).Returns(repo);

        var sut = new UpdateSprintHandler(_sprints, _repos, _uow);
        var cmd = new UpdateSprintCommand(sprint.Id, "Sprint 1", "Goal", start, start.AddDays(-1), ownerId, Array.Empty<string>());

        Func<Task> act = async () => await sut.Handle(cmd, CancellationToken.None);

        await act.Should().ThrowAsync<DomainException>().WithMessage("*End date*");
    }

    [Fact]
    public async Task Handle_throws_KeyNotFoundException_when_sprint_missing()
    {
        _sprints.GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns((Sprint?)null);

        var sut = new UpdateSprintHandler(_sprints, _repos, _uow);
        var start = DateTime.UtcNow.Date;
        var cmd = new UpdateSprintCommand(Guid.NewGuid(), "Sprint 1", "Goal", start, start.AddDays(7), Guid.NewGuid(), Array.Empty<string>());

        Func<Task> act = async () => await sut.Handle(cmd, CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>();
    }
}

public class DeleteSprintHandlerTests
{
    private readonly IProjectRepositoryStore _repos = Substitute.For<IProjectRepositoryStore>();
    private readonly ISprintRepository _sprints = Substitute.For<ISprintRepository>();
    private readonly IUnitOfWork _uow = Substitute.For<IUnitOfWork>();

    [Fact]
    public async Task Handle_removes_sprint_when_owner()
    {
        var ownerId = Guid.NewGuid();
        var repo = ProjectRepository.Create("Repo", "repo", "", ownerId);
        var start = DateTime.UtcNow.Date;
        var sprint = Sprint.Create(repo.Id, "Sprint 1", "Goal", start, start.AddDays(7));

        _sprints.GetByIdAsync(sprint.Id, Arg.Any<CancellationToken>()).Returns(sprint);
        _repos.GetByIdAsync(repo.Id, Arg.Any<CancellationToken>()).Returns(repo);

        var sut = new DeleteSprintHandler(_sprints, _repos, _uow);
        var cmd = new DeleteSprintCommand(sprint.Id, ownerId, Array.Empty<string>());

        await sut.Handle(cmd, CancellationToken.None);

        _sprints.Received(1).Remove(sprint);
        await _uow.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_throws_UnauthorizedAccessException_for_non_owner_non_admin()
    {
        var repo = ProjectRepository.Create("Repo", "repo", "", Guid.NewGuid());
        var start = DateTime.UtcNow.Date;
        var sprint = Sprint.Create(repo.Id, "Sprint 1", "Goal", start, start.AddDays(7));

        _sprints.GetByIdAsync(sprint.Id, Arg.Any<CancellationToken>()).Returns(sprint);
        _repos.GetByIdAsync(repo.Id, Arg.Any<CancellationToken>()).Returns(repo);

        var sut = new DeleteSprintHandler(_sprints, _repos, _uow);
        var cmd = new DeleteSprintCommand(sprint.Id, Guid.NewGuid(), new[] { "User" });

        Func<Task> act = async () => await sut.Handle(cmd, CancellationToken.None);

        await act.Should().ThrowAsync<UnauthorizedAccessException>();
        await _uow.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_is_noop_when_sprint_missing()
    {
        _sprints.GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns((Sprint?)null);

        var sut = new DeleteSprintHandler(_sprints, _repos, _uow);
        var cmd = new DeleteSprintCommand(Guid.NewGuid(), Guid.NewGuid(), Array.Empty<string>());

        await sut.Handle(cmd, CancellationToken.None);

        _sprints.DidNotReceive().Remove(Arg.Any<Sprint>());
        await _uow.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}
