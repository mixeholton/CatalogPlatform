using Catalog.Application.Common;
using Catalog.Application.Scrum.WorkItems.Commands;
using Catalog.Domain.Common;
using Catalog.Domain.Scrum;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Catalog.UnitTests.Application.Scrum;

public class CreateWorkItemHandlerHierarchyTests
{
    private readonly IWorkItemRepository _items = Substitute.For<IWorkItemRepository>();
    private readonly IProjectRepositoryStore _repos = Substitute.For<IProjectRepositoryStore>();
    private readonly ISprintRepository _sprints = Substitute.For<ISprintRepository>();
    private readonly IUnitOfWork _uow = Substitute.For<IUnitOfWork>();

    [Fact]
    public async Task Handle_sets_ParentId_when_parent_is_valid()
    {
        var ownerId = Guid.NewGuid();
        var repo = ProjectRepository.Create("Repo", "repo", "", ownerId);
        var epic = WorkItem.Create(repo.Id, null, WorkItemType.Epic, "Epic", "", "todo", WorkItemPriority.Medium, null, null, 0);

        _repos.GetByIdAsync(repo.Id, Arg.Any<CancellationToken>()).Returns(repo);
        _items.GetByIdAsync(epic.Id, Arg.Any<CancellationToken>()).Returns(epic);
        _items.GetMaxRankAsync(repo.Id, "todo", Arg.Any<CancellationToken>()).Returns(0);

        var sut = new CreateWorkItemHandler(_repos, _items, _sprints, _uow);
        var cmd = new CreateWorkItemCommand(repo.Id, null, "Story", "Story", "", "todo", "Medium", null, null, epic.Id, null, null, null, 0, ownerId, Array.Empty<string>());

        var id = await sut.Handle(cmd, CancellationToken.None);

        id.Should().NotBeEmpty();
        await _items.Received(1).AddAsync(Arg.Is<WorkItem>(w => w.ParentId == epic.Id), Arg.Any<CancellationToken>());
        await _uow.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_throws_KeyNotFoundException_when_parent_missing()
    {
        var ownerId = Guid.NewGuid();
        var repo = ProjectRepository.Create("Repo", "repo", "", ownerId);

        _repos.GetByIdAsync(repo.Id, Arg.Any<CancellationToken>()).Returns(repo);
        _items.GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns((WorkItem?)null);
        _items.GetMaxRankAsync(repo.Id, "todo", Arg.Any<CancellationToken>()).Returns(0);

        var sut = new CreateWorkItemHandler(_repos, _items, _sprints, _uow);
        var cmd = new CreateWorkItemCommand(repo.Id, null, "Story", "Story", "", "todo", "Medium", null, null, Guid.NewGuid(), null, null, null, 0, ownerId, Array.Empty<string>());

        Func<Task> act = async () => await sut.Handle(cmd, CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>();
    }

    [Fact]
    public async Task Handle_throws_DomainException_when_parent_is_in_different_repository()
    {
        var ownerId = Guid.NewGuid();
        var repo = ProjectRepository.Create("Repo", "repo", "", ownerId);
        var otherRepoEpic = WorkItem.Create(Guid.NewGuid(), null, WorkItemType.Epic, "Epic", "", "todo", WorkItemPriority.Medium, null, null, 0);

        _repos.GetByIdAsync(repo.Id, Arg.Any<CancellationToken>()).Returns(repo);
        _items.GetByIdAsync(otherRepoEpic.Id, Arg.Any<CancellationToken>()).Returns(otherRepoEpic);
        _items.GetMaxRankAsync(repo.Id, "todo", Arg.Any<CancellationToken>()).Returns(0);

        var sut = new CreateWorkItemHandler(_repos, _items, _sprints, _uow);
        var cmd = new CreateWorkItemCommand(repo.Id, null, "Story", "Story", "", "todo", "Medium", null, null, otherRepoEpic.Id, null, null, null, 0, ownerId, Array.Empty<string>());

        Func<Task> act = async () => await sut.Handle(cmd, CancellationToken.None);

        await act.Should().ThrowAsync<DomainException>();
    }

    [Fact]
    public async Task Handle_throws_DomainException_for_invalid_hierarchy()
    {
        var ownerId = Guid.NewGuid();
        var repo = ProjectRepository.Create("Repo", "repo", "", ownerId);
        var bug = WorkItem.Create(repo.Id, null, WorkItemType.Bug, "Bug", "", "todo", WorkItemPriority.Medium, null, null, 0);

        _repos.GetByIdAsync(repo.Id, Arg.Any<CancellationToken>()).Returns(repo);
        _items.GetByIdAsync(bug.Id, Arg.Any<CancellationToken>()).Returns(bug);
        _items.GetMaxRankAsync(repo.Id, "todo", Arg.Any<CancellationToken>()).Returns(0);

        var sut = new CreateWorkItemHandler(_repos, _items, _sprints, _uow);
        // a Bug cannot be the parent of an Epic
        var cmd = new CreateWorkItemCommand(repo.Id, null, "Epic", "Epic", "", "todo", "Medium", null, null, bug.Id, null, null, null, 0, ownerId, Array.Empty<string>());

        Func<Task> act = async () => await sut.Handle(cmd, CancellationToken.None);

        await act.Should().ThrowAsync<DomainException>().WithMessage("*cannot be a parent of*");
    }
}

public class UpdateWorkItemHandlerHierarchyTests
{
    private readonly IWorkItemRepository _items = Substitute.For<IWorkItemRepository>();
    private readonly IProjectRepositoryStore _repos = Substitute.For<IProjectRepositoryStore>();
    private readonly ISprintRepository _sprints = Substitute.For<ISprintRepository>();
    private readonly IUnitOfWork _uow = Substitute.For<IUnitOfWork>();

    [Fact]
    public async Task Handle_updates_ParentId_when_parent_is_valid()
    {
        var ownerId = Guid.NewGuid();
        var repo = ProjectRepository.Create("Repo", "repo", "", ownerId);
        var epic = WorkItem.Create(repo.Id, null, WorkItemType.Epic, "Epic", "", "todo", WorkItemPriority.Medium, null, null, 0);
        var story = WorkItem.Create(repo.Id, null, WorkItemType.Story, "Story", "", "todo", WorkItemPriority.Medium, null, null, 0);

        _items.GetByIdAsync(story.Id, Arg.Any<CancellationToken>()).Returns(story);
        _items.GetByIdAsync(epic.Id, Arg.Any<CancellationToken>()).Returns(epic);
        _repos.GetByIdAsync(repo.Id, Arg.Any<CancellationToken>()).Returns(repo);

        var sut = new UpdateWorkItemHandler(_items, _repos, _sprints, _uow);
        var cmd = new UpdateWorkItemCommand(story.Id, "Story", "", "Story", "Medium", null, null, null, epic.Id, null, null, null, 0, ownerId, Array.Empty<string>());

        await sut.Handle(cmd, CancellationToken.None);

        story.ParentId.Should().Be(epic.Id);
        _items.Received(1).Update(story);
        await _uow.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_throws_DomainException_for_invalid_hierarchy()
    {
        var ownerId = Guid.NewGuid();
        var repo = ProjectRepository.Create("Repo", "repo", "", ownerId);
        var task = WorkItem.Create(repo.Id, null, WorkItemType.Task, "Task", "", "todo", WorkItemPriority.Medium, null, null, 0);
        var bug = WorkItem.Create(repo.Id, null, WorkItemType.Bug, "Bug", "", "todo", WorkItemPriority.Medium, null, null, 0);

        _items.GetByIdAsync(task.Id, Arg.Any<CancellationToken>()).Returns(task);
        _items.GetByIdAsync(bug.Id, Arg.Any<CancellationToken>()).Returns(bug);
        _repos.GetByIdAsync(repo.Id, Arg.Any<CancellationToken>()).Returns(repo);

        var sut = new UpdateWorkItemHandler(_items, _repos, _sprints, _uow);
        // a Task cannot be the parent of a Bug
        var cmd = new UpdateWorkItemCommand(bug.Id, "Bug", "", "Bug", "Medium", null, null, null, task.Id, null, null, null, 0, ownerId, Array.Empty<string>());

        Func<Task> act = async () => await sut.Handle(cmd, CancellationToken.None);

        await act.Should().ThrowAsync<DomainException>().WithMessage("*cannot be a parent of*");
    }
}

public class AddWorkItemCommitLinkHandlerTests
{
    private readonly IWorkItemRepository _items = Substitute.For<IWorkItemRepository>();
    private readonly IProjectRepositoryStore _repos = Substitute.For<IProjectRepositoryStore>();
    private readonly IUnitOfWork _uow = Substitute.For<IUnitOfWork>();

    [Fact]
    public async Task Handle_adds_commit_link_when_owner()
    {
        var ownerId = Guid.NewGuid();
        var repo = ProjectRepository.Create("Repo", "repo", "", ownerId);
        var item = WorkItem.Create(repo.Id, null, WorkItemType.Bug, "Bug", "", "todo", WorkItemPriority.Medium, null, null, 0);

        _items.GetByIdAsync(item.Id, Arg.Any<CancellationToken>()).Returns(item);
        _repos.GetByIdAsync(repo.Id, Arg.Any<CancellationToken>()).Returns(repo);

        var sut = new AddWorkItemCommitLinkHandler(_repos, _items, _uow);
        var cmd = new AddWorkItemCommitLinkCommand(item.Id, "a1b2c3d", "Fix it", null, "Ada", null, ownerId, Array.Empty<string>());

        var linkId = await sut.Handle(cmd, CancellationToken.None);

        item.CommitLinks.Should().ContainSingle(c => c.Id == linkId && c.Sha == "a1b2c3d");
        _items.Received(1).Update(item);
        await _uow.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_throws_UnauthorizedAccessException_for_non_owner_non_admin()
    {
        var repo = ProjectRepository.Create("Repo", "repo", "", Guid.NewGuid());
        var item = WorkItem.Create(repo.Id, null, WorkItemType.Bug, "Bug", "", "todo", WorkItemPriority.Medium, null, null, 0);

        _items.GetByIdAsync(item.Id, Arg.Any<CancellationToken>()).Returns(item);
        _repos.GetByIdAsync(repo.Id, Arg.Any<CancellationToken>()).Returns(repo);

        var sut = new AddWorkItemCommitLinkHandler(_repos, _items, _uow);
        var cmd = new AddWorkItemCommitLinkCommand(item.Id, "a1b2c3d", null, null, null, null, Guid.NewGuid(), new[] { "User" });

        Func<Task> act = async () => await sut.Handle(cmd, CancellationToken.None);

        await act.Should().ThrowAsync<UnauthorizedAccessException>();
        await _uow.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_throws_KeyNotFoundException_when_item_missing()
    {
        _items.GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns((WorkItem?)null);

        var sut = new AddWorkItemCommitLinkHandler(_repos, _items, _uow);
        var cmd = new AddWorkItemCommitLinkCommand(Guid.NewGuid(), "a1b2c3d", null, null, null, null, Guid.NewGuid(), Array.Empty<string>());

        Func<Task> act = async () => await sut.Handle(cmd, CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>();
    }
}

public class RemoveWorkItemCommitLinkHandlerTests
{
    private readonly IWorkItemRepository _items = Substitute.For<IWorkItemRepository>();
    private readonly IProjectRepositoryStore _repos = Substitute.For<IProjectRepositoryStore>();
    private readonly IUnitOfWork _uow = Substitute.For<IUnitOfWork>();

    [Fact]
    public async Task Handle_removes_commit_link_when_owner()
    {
        var ownerId = Guid.NewGuid();
        var repo = ProjectRepository.Create("Repo", "repo", "", ownerId);
        var item = WorkItem.Create(repo.Id, null, WorkItemType.Bug, "Bug", "", "todo", WorkItemPriority.Medium, null, null, 0);
        var linkId = item.AddCommitLink("a1b2c3d", null, null, null, null, ownerId);

        _items.GetByIdAsync(item.Id, Arg.Any<CancellationToken>()).Returns(item);
        _repos.GetByIdAsync(repo.Id, Arg.Any<CancellationToken>()).Returns(repo);

        var sut = new RemoveWorkItemCommitLinkHandler(_repos, _items, _uow);
        var cmd = new RemoveWorkItemCommitLinkCommand(item.Id, linkId, ownerId, Array.Empty<string>());

        await sut.Handle(cmd, CancellationToken.None);

        item.CommitLinks.Should().BeEmpty();
        _items.Received(1).Update(item);
        await _uow.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_throws_UnauthorizedAccessException_for_non_owner_non_admin()
    {
        var repo = ProjectRepository.Create("Repo", "repo", "", Guid.NewGuid());
        var item = WorkItem.Create(repo.Id, null, WorkItemType.Bug, "Bug", "", "todo", WorkItemPriority.Medium, null, null, 0);
        var linkId = item.AddCommitLink("a1b2c3d", null, null, null, null, repo.OwnerUserId);

        _items.GetByIdAsync(item.Id, Arg.Any<CancellationToken>()).Returns(item);
        _repos.GetByIdAsync(repo.Id, Arg.Any<CancellationToken>()).Returns(repo);

        var sut = new RemoveWorkItemCommitLinkHandler(_repos, _items, _uow);
        var cmd = new RemoveWorkItemCommitLinkCommand(item.Id, linkId, Guid.NewGuid(), new[] { "User" });

        Func<Task> act = async () => await sut.Handle(cmd, CancellationToken.None);

        await act.Should().ThrowAsync<UnauthorizedAccessException>();
        await _uow.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_throws_KeyNotFoundException_for_unknown_commit_link()
    {
        var ownerId = Guid.NewGuid();
        var repo = ProjectRepository.Create("Repo", "repo", "", ownerId);
        var item = WorkItem.Create(repo.Id, null, WorkItemType.Bug, "Bug", "", "todo", WorkItemPriority.Medium, null, null, 0);

        _items.GetByIdAsync(item.Id, Arg.Any<CancellationToken>()).Returns(item);
        _repos.GetByIdAsync(repo.Id, Arg.Any<CancellationToken>()).Returns(repo);

        var sut = new RemoveWorkItemCommitLinkHandler(_repos, _items, _uow);
        var cmd = new RemoveWorkItemCommitLinkCommand(item.Id, Guid.NewGuid(), ownerId, Array.Empty<string>());

        Func<Task> act = async () => await sut.Handle(cmd, CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>();
    }
}
