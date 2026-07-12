using Catalog.Application.Common;
using Catalog.Application.Scrum.WorkItems.Commands;
using Catalog.Domain.Scrum;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Catalog.UnitTests.Application.Scrum;

public class MoveWorkItemHandlerTests
{
    private readonly IWorkItemRepository _items = Substitute.For<IWorkItemRepository>();
    private readonly IProjectRepositoryStore _repos = Substitute.For<IProjectRepositoryStore>();
    private readonly IUnitOfWork _uow = Substitute.For<IUnitOfWork>();

    [Fact]
    public async Task Handle_moves_item_when_owner()
    {
        var ownerId = Guid.NewGuid();
        var repo = ProjectRepository.Create("Repo", "repo", "", ownerId);
        var item = WorkItem.Create(repo.Id, null, WorkItemType.Task, "Title", "", "todo", WorkItemPriority.Low, null, null, 0);

        _items.GetByIdAsync(item.Id, Arg.Any<CancellationToken>()).Returns(item);
        _repos.GetByIdAsync(repo.Id, Arg.Any<CancellationToken>()).Returns(repo);

        var sut = new MoveWorkItemHandler(_items, _repos, _uow);
        var cmd = new MoveWorkItemCommand(item.Id, "in-progress", 1, ownerId, Array.Empty<string>());

        await sut.Handle(cmd, CancellationToken.None);

        item.Status.Should().Be("in-progress");
        item.Rank.Should().Be(1);
        _items.Received(1).Update(item);
        await _uow.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_throws_UnauthorizedAccessException_for_non_owner_non_admin()
    {
        var repo = ProjectRepository.Create("Repo", "repo", "", Guid.NewGuid());
        var item = WorkItem.Create(repo.Id, null, WorkItemType.Task, "Title", "", "todo", WorkItemPriority.Low, null, null, 0);

        _items.GetByIdAsync(item.Id, Arg.Any<CancellationToken>()).Returns(item);
        _repos.GetByIdAsync(repo.Id, Arg.Any<CancellationToken>()).Returns(repo);

        var sut = new MoveWorkItemHandler(_items, _repos, _uow);
        var cmd = new MoveWorkItemCommand(item.Id, "in-progress", 1, Guid.NewGuid(), new[] { "User" });

        Func<Task> act = async () => await sut.Handle(cmd, CancellationToken.None);

        await act.Should().ThrowAsync<UnauthorizedAccessException>();
        await _uow.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_throws_KeyNotFoundException_when_item_missing()
    {
        _items.GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns((WorkItem?)null);

        var sut = new MoveWorkItemHandler(_items, _repos, _uow);
        var cmd = new MoveWorkItemCommand(Guid.NewGuid(), "in-progress", 1, Guid.NewGuid(), Array.Empty<string>());

        Func<Task> act = async () => await sut.Handle(cmd, CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>();
    }
}
