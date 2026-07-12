using Catalog.Application.Scrum.Backlogs.Queries;
using Catalog.Domain.Scrum;
using FluentAssertions;
using Xunit;

namespace Catalog.UnitTests.Integration.Scrum;

public class BacklogItemsQueriesTests
{
    private static (CatalogDbFixture fx, Guid ownerId, Backlog backlog, Guid assignee) SeedBoard()
    {
        var fx = new CatalogDbFixture();
        var ownerId = Guid.NewGuid();
        var assignee = Guid.NewGuid();

        var repo = ProjectRepository.Create("Repo", "repo", "", ownerId);
        var backlog = Backlog.Create(repo.Id, "Backlog", "");

        var item1 = WorkItem.Create(repo.Id, backlog.Id, WorkItemType.Story, "Story A", "", "todo", WorkItemPriority.Low, 3, null, 0);
        var item2 = WorkItem.Create(repo.Id, backlog.Id, WorkItemType.Bug, "Bug B", "", "in-progress", WorkItemPriority.High, 5, assignee, 1);
        var item3 = WorkItem.Create(repo.Id, backlog.Id, WorkItemType.Task, "Task C", "", "todo", WorkItemPriority.Critical, 1, null, 2);

        fx.Db.ScrumRepositories.Add(repo);
        fx.Db.ScrumBacklogs.Add(backlog);
        fx.Db.ScrumWorkItems.AddRange(item1, item2, item3);
        fx.Db.SaveChanges();

        return (fx, ownerId, backlog, assignee);
    }

    [Fact]
    public async Task GetBacklogItems_filters_by_type()
    {
        var (fx, ownerId, backlog, _) = SeedBoard();
        using (fx)
        {
            var handler = new GetBacklogItemsHandler(fx.ReadOnly);

            var result = await handler.Handle(new GetBacklogItemsQuery(backlog.Id, ownerId, IsAdmin: false, Type: "Bug"), CancellationToken.None);

            result.Items.Should().ContainSingle(i => i.Title == "Bug B");
        }
    }

    [Fact]
    public async Task GetBacklogItems_filters_by_status()
    {
        var (fx, ownerId, backlog, _) = SeedBoard();
        using (fx)
        {
            var handler = new GetBacklogItemsHandler(fx.ReadOnly);

            var result = await handler.Handle(new GetBacklogItemsQuery(backlog.Id, ownerId, IsAdmin: false, Status: "todo"), CancellationToken.None);

            result.TotalCount.Should().Be(2);
            result.Items.Select(i => i.Title).Should().BeEquivalentTo("Story A", "Task C");
        }
    }

    [Fact]
    public async Task GetBacklogItems_filters_by_priority()
    {
        var (fx, ownerId, backlog, _) = SeedBoard();
        using (fx)
        {
            var handler = new GetBacklogItemsHandler(fx.ReadOnly);

            var result = await handler.Handle(new GetBacklogItemsQuery(backlog.Id, ownerId, IsAdmin: false, Priority: "Critical"), CancellationToken.None);

            result.Items.Should().ContainSingle(i => i.Title == "Task C");
        }
    }

    [Fact]
    public async Task GetBacklogItems_filters_by_assignee_and_unassigned()
    {
        var (fx, ownerId, backlog, assignee) = SeedBoard();
        using (fx)
        {
            var handler = new GetBacklogItemsHandler(fx.ReadOnly);

            var assigned = await handler.Handle(new GetBacklogItemsQuery(backlog.Id, ownerId, IsAdmin: false, AssigneeUserId: assignee), CancellationToken.None);
            assigned.Items.Should().ContainSingle(i => i.Title == "Bug B");

            var unassigned = await handler.Handle(new GetBacklogItemsQuery(backlog.Id, ownerId, IsAdmin: false, Unassigned: true), CancellationToken.None);
            unassigned.TotalCount.Should().Be(2);
            unassigned.Items.Select(i => i.Title).Should().BeEquivalentTo("Story A", "Task C");
        }
    }

    [Fact]
    public async Task GetBacklogItems_sorts_by_priority_descending()
    {
        var (fx, ownerId, backlog, _) = SeedBoard();
        using (fx)
        {
            var handler = new GetBacklogItemsHandler(fx.ReadOnly);

            var result = await handler.Handle(new GetBacklogItemsQuery(backlog.Id, ownerId, IsAdmin: false, Sort: "priority"), CancellationToken.None);

            result.Items.Select(i => i.Title).Should().ContainInOrder("Task C", "Bug B", "Story A");
        }
    }

    [Fact]
    public async Task GetBacklogItems_returns_empty_for_non_owner_non_admin()
    {
        var (fx, _, backlog, _) = SeedBoard();
        using (fx)
        {
            var handler = new GetBacklogItemsHandler(fx.ReadOnly);

            var result = await handler.Handle(new GetBacklogItemsQuery(backlog.Id, Guid.NewGuid(), IsAdmin: false), CancellationToken.None);

            result.TotalCount.Should().Be(0);
        }
    }

    [Fact]
    public async Task GetBacklogItems_pagination_works()
    {
        using var fx = new CatalogDbFixture();
        var ownerId = Guid.NewGuid();
        var repo = ProjectRepository.Create("Repo", "repo", "", ownerId);
        var backlog = Backlog.Create(repo.Id, "Backlog", "");

        fx.Db.ScrumRepositories.Add(repo);
        fx.Db.ScrumBacklogs.Add(backlog);
        for (var i = 0; i < 30; i++)
        {
            fx.Db.ScrumWorkItems.Add(WorkItem.Create(
                repo.Id, backlog.Id, WorkItemType.Task, $"Item {i:D2}", "", "todo", WorkItemPriority.Medium, null, null, i));
        }
        await fx.Db.SaveChangesAsync();

        var handler = new GetBacklogItemsHandler(fx.ReadOnly);

        var page1 = await handler.Handle(new GetBacklogItemsQuery(backlog.Id, ownerId, IsAdmin: false, Page: 1, PageSize: 10), CancellationToken.None);
        var page3 = await handler.Handle(new GetBacklogItemsQuery(backlog.Id, ownerId, IsAdmin: false, Page: 3, PageSize: 10), CancellationToken.None);

        page1.Items.Should().HaveCount(10);
        page1.TotalCount.Should().Be(30);
        page1.TotalPages.Should().Be(3);
        page3.Items.Should().HaveCount(10);
        page3.HasNext.Should().BeFalse();
    }
}
