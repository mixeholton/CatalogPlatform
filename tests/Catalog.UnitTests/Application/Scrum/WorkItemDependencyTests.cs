using Catalog.Application.Common;
using Catalog.Application.Scrum.WorkItems.Commands;
using Catalog.Domain.Common;
using Catalog.Domain.Scrum;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Catalog.UnitTests.Application.Scrum;

public class AddWorkItemDependencyHandlerTests
{
    private readonly IWorkItemRepository _items = Substitute.For<IWorkItemRepository>();
    private readonly IProjectRepositoryStore _repos = Substitute.For<IProjectRepositoryStore>();
    private readonly IUnitOfWork _uow = Substitute.For<IUnitOfWork>();

    private void NoCycles(Guid repoId, params WorkItem[] items)
    {
        var graph = items.ToDictionary(
            x => x.Id,
            x => (IReadOnlyList<Guid>)x.Dependencies.Select(d => d.DependsOnWorkItemId).ToList());
        _items.GetDependencyGraphAsync(repoId, Arg.Any<CancellationToken>())
            .Returns((IReadOnlyDictionary<Guid, IReadOnlyList<Guid>>)graph);
    }

    [Fact]
    public async Task Handle_adds_dependency_when_valid()
    {
        var ownerId = Guid.NewGuid();
        var repo = ProjectRepository.Create("Repo", "repo", "", ownerId);
        var item = WorkItem.Create(repo.Id, null, WorkItemType.Task, "Task", "", "todo", WorkItemPriority.Medium, null, null, 0);
        var dependsOn = WorkItem.Create(repo.Id, null, WorkItemType.Story, "Story", "", "todo", WorkItemPriority.Medium, null, null, 0);

        _items.GetByIdAsync(item.Id, Arg.Any<CancellationToken>()).Returns(item);
        _items.GetByIdAsync(dependsOn.Id, Arg.Any<CancellationToken>()).Returns(dependsOn);
        _repos.GetByIdAsync(repo.Id, Arg.Any<CancellationToken>()).Returns(repo);
        NoCycles(repo.Id, item, dependsOn);

        var sut = new AddWorkItemDependencyHandler(_repos, _items, _uow);
        var cmd = new AddWorkItemDependencyCommand(item.Id, dependsOn.Id, ownerId, Array.Empty<string>());

        var depId = await sut.Handle(cmd, CancellationToken.None);

        item.Dependencies.Should().ContainSingle(d => d.Id == depId && d.DependsOnWorkItemId == dependsOn.Id);
        _items.Received(1).Update(item);
        await _uow.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_throws_DomainException_for_self_dependency()
    {
        var ownerId = Guid.NewGuid();
        var repo = ProjectRepository.Create("Repo", "repo", "", ownerId);
        var item = WorkItem.Create(repo.Id, null, WorkItemType.Task, "Task", "", "todo", WorkItemPriority.Medium, null, null, 0);

        _items.GetByIdAsync(item.Id, Arg.Any<CancellationToken>()).Returns(item);
        _repos.GetByIdAsync(repo.Id, Arg.Any<CancellationToken>()).Returns(repo);
        NoCycles(repo.Id, item);

        var sut = new AddWorkItemDependencyHandler(_repos, _items, _uow);
        var cmd = new AddWorkItemDependencyCommand(item.Id, item.Id, ownerId, Array.Empty<string>());

        Func<Task> act = async () => await sut.Handle(cmd, CancellationToken.None);

        // A self-dependency is also a trivial cycle, so the BFS cycle check
        // (which runs before WorkItem.AddDependency's own self-check) catches it first.
        await act.Should().ThrowAsync<DomainException>().WithMessage("*cycle*");
    }

    [Fact]
    public async Task Handle_throws_DomainException_for_cross_repository_dependency()
    {
        var ownerId = Guid.NewGuid();
        var repo = ProjectRepository.Create("Repo", "repo", "", ownerId);
        var item = WorkItem.Create(repo.Id, null, WorkItemType.Task, "Task", "", "todo", WorkItemPriority.Medium, null, null, 0);
        var otherRepoItem = WorkItem.Create(Guid.NewGuid(), null, WorkItemType.Story, "Story", "", "todo", WorkItemPriority.Medium, null, null, 0);

        _items.GetByIdAsync(item.Id, Arg.Any<CancellationToken>()).Returns(item);
        _items.GetByIdAsync(otherRepoItem.Id, Arg.Any<CancellationToken>()).Returns(otherRepoItem);
        _repos.GetByIdAsync(repo.Id, Arg.Any<CancellationToken>()).Returns(repo);

        var sut = new AddWorkItemDependencyHandler(_repos, _items, _uow);
        var cmd = new AddWorkItemDependencyCommand(item.Id, otherRepoItem.Id, ownerId, Array.Empty<string>());

        Func<Task> act = async () => await sut.Handle(cmd, CancellationToken.None);

        await act.Should().ThrowAsync<DomainException>().WithMessage("*same repository*");
    }

    [Fact]
    public async Task Handle_throws_DomainException_when_dependency_would_create_a_cycle()
    {
        var ownerId = Guid.NewGuid();
        var repo = ProjectRepository.Create("Repo", "repo", "", ownerId);
        var a = WorkItem.Create(repo.Id, null, WorkItemType.Task, "A", "", "todo", WorkItemPriority.Medium, null, null, 0);
        var b = WorkItem.Create(repo.Id, null, WorkItemType.Task, "B", "", "todo", WorkItemPriority.Medium, null, null, 0);

        // b already depends on a; adding "a depends on b" would create a cycle
        b.AddDependency(a.Id, ownerId);

        _items.GetByIdAsync(a.Id, Arg.Any<CancellationToken>()).Returns(a);
        _items.GetByIdAsync(b.Id, Arg.Any<CancellationToken>()).Returns(b);
        _repos.GetByIdAsync(repo.Id, Arg.Any<CancellationToken>()).Returns(repo);
        NoCycles(repo.Id, a, b);

        var sut = new AddWorkItemDependencyHandler(_repos, _items, _uow);
        var cmd = new AddWorkItemDependencyCommand(a.Id, b.Id, ownerId, Array.Empty<string>());

        Func<Task> act = async () => await sut.Handle(cmd, CancellationToken.None);

        await act.Should().ThrowAsync<DomainException>().WithMessage("*cycle*");
    }

    [Fact]
    public async Task Handle_throws_KeyNotFoundException_when_item_missing()
    {
        _items.GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns((WorkItem?)null);

        var sut = new AddWorkItemDependencyHandler(_repos, _items, _uow);
        var cmd = new AddWorkItemDependencyCommand(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Array.Empty<string>());

        Func<Task> act = async () => await sut.Handle(cmd, CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>();
    }

    [Fact]
    public async Task Handle_throws_KeyNotFoundException_when_dependsOn_missing()
    {
        var ownerId = Guid.NewGuid();
        var repo = ProjectRepository.Create("Repo", "repo", "", ownerId);
        var item = WorkItem.Create(repo.Id, null, WorkItemType.Task, "Task", "", "todo", WorkItemPriority.Medium, null, null, 0);

        _items.GetByIdAsync(item.Id, Arg.Any<CancellationToken>()).Returns(item);
        _items.GetByIdAsync(Arg.Is<Guid>(g => g != item.Id), Arg.Any<CancellationToken>()).Returns((WorkItem?)null);
        _repos.GetByIdAsync(repo.Id, Arg.Any<CancellationToken>()).Returns(repo);

        var sut = new AddWorkItemDependencyHandler(_repos, _items, _uow);
        var cmd = new AddWorkItemDependencyCommand(item.Id, Guid.NewGuid(), ownerId, Array.Empty<string>());

        Func<Task> act = async () => await sut.Handle(cmd, CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>();
    }
}

public class RemoveWorkItemDependencyHandlerTests
{
    private readonly IWorkItemRepository _items = Substitute.For<IWorkItemRepository>();
    private readonly IProjectRepositoryStore _repos = Substitute.For<IProjectRepositoryStore>();
    private readonly IUnitOfWork _uow = Substitute.For<IUnitOfWork>();

    [Fact]
    public async Task Handle_removes_dependency_when_owner()
    {
        var ownerId = Guid.NewGuid();
        var repo = ProjectRepository.Create("Repo", "repo", "", ownerId);
        var item = WorkItem.Create(repo.Id, null, WorkItemType.Task, "Task", "", "todo", WorkItemPriority.Medium, null, null, 0);
        var depId = item.AddDependency(Guid.NewGuid(), ownerId);

        _items.GetByIdAsync(item.Id, Arg.Any<CancellationToken>()).Returns(item);
        _repos.GetByIdAsync(repo.Id, Arg.Any<CancellationToken>()).Returns(repo);

        var sut = new RemoveWorkItemDependencyHandler(_repos, _items, _uow);
        var cmd = new RemoveWorkItemDependencyCommand(item.Id, depId, ownerId, Array.Empty<string>());

        await sut.Handle(cmd, CancellationToken.None);

        item.Dependencies.Should().BeEmpty();
        _items.Received(1).Update(item);
        await _uow.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_throws_UnauthorizedAccessException_for_non_owner_non_admin()
    {
        var repo = ProjectRepository.Create("Repo", "repo", "", Guid.NewGuid());
        var item = WorkItem.Create(repo.Id, null, WorkItemType.Task, "Task", "", "todo", WorkItemPriority.Medium, null, null, 0);
        var depId = item.AddDependency(Guid.NewGuid(), repo.OwnerUserId);

        _items.GetByIdAsync(item.Id, Arg.Any<CancellationToken>()).Returns(item);
        _repos.GetByIdAsync(repo.Id, Arg.Any<CancellationToken>()).Returns(repo);

        var sut = new RemoveWorkItemDependencyHandler(_repos, _items, _uow);
        var cmd = new RemoveWorkItemDependencyCommand(item.Id, depId, Guid.NewGuid(), new[] { "User" });

        Func<Task> act = async () => await sut.Handle(cmd, CancellationToken.None);

        await act.Should().ThrowAsync<UnauthorizedAccessException>();
        await _uow.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_throws_KeyNotFoundException_for_unknown_dependency()
    {
        var ownerId = Guid.NewGuid();
        var repo = ProjectRepository.Create("Repo", "repo", "", ownerId);
        var item = WorkItem.Create(repo.Id, null, WorkItemType.Task, "Task", "", "todo", WorkItemPriority.Medium, null, null, 0);

        _items.GetByIdAsync(item.Id, Arg.Any<CancellationToken>()).Returns(item);
        _repos.GetByIdAsync(repo.Id, Arg.Any<CancellationToken>()).Returns(repo);

        var sut = new RemoveWorkItemDependencyHandler(_repos, _items, _uow);
        var cmd = new RemoveWorkItemDependencyCommand(item.Id, Guid.NewGuid(), ownerId, Array.Empty<string>());

        Func<Task> act = async () => await sut.Handle(cmd, CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>();
    }
}
