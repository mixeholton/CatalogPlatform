using Catalog.Application.Scrum.WorkItems.Queries;
using Catalog.Domain.Scrum;
using FluentAssertions;
using Xunit;

namespace Catalog.UnitTests.Integration.Scrum;

public class WorkItemHierarchyQueriesTests
{
    [Fact]
    public async Task GetWorkItemById_returns_ParentTitle_Children_and_CommitLinks()
    {
        using var fx = new CatalogDbFixture();
        var ownerId = Guid.NewGuid();
        var repo = ProjectRepository.Create("Repo", "repo", "", ownerId);

        var epic = WorkItem.Create(repo.Id, null, WorkItemType.Epic, "Epic", "", "todo", WorkItemPriority.Medium, null, null, 0);
        var story = WorkItem.Create(repo.Id, null, WorkItemType.Story, "Story", "", "todo", WorkItemPriority.Medium, null, null, 0);
        var task = WorkItem.Create(repo.Id, null, WorkItemType.Task, "Task", "", "todo", WorkItemPriority.Medium, null, null, 0);

        story.SetParent(epic.Id, WorkItemType.Epic);
        task.SetParent(story.Id, WorkItemType.Story);

        var commitId = story.AddCommitLink("a1b2c3d", "Initial work", "https://example.com/commit/a1b2c3d", "Ada Lovelace", null, ownerId);

        fx.Db.ScrumRepositories.Add(repo);
        fx.Db.ScrumWorkItems.AddRange(epic, story, task);
        await fx.Db.SaveChangesAsync();

        var handler = new GetWorkItemByIdHandler(fx.ReadOnly);

        var storyDetail = await handler.Handle(new GetWorkItemByIdQuery(story.Id, ownerId, IsAdmin: false), CancellationToken.None);

        storyDetail.Should().NotBeNull();
        storyDetail!.Item.ParentId.Should().Be(epic.Id);
        storyDetail.ParentTitle.Should().Be("Epic");
        storyDetail.Children.Should().ContainSingle(c => c.Id == task.Id);
        storyDetail.CommitLinks.Should().ContainSingle(c => c.Id == commitId && c.Sha == "a1b2c3d" && c.Author == "Ada Lovelace");

        var epicDetail = await handler.Handle(new GetWorkItemByIdQuery(epic.Id, ownerId, IsAdmin: false), CancellationToken.None);

        epicDetail.Should().NotBeNull();
        epicDetail!.ParentTitle.Should().BeNull();
        epicDetail.Children.Should().ContainSingle(c => c.Id == story.Id);
        epicDetail.CommitLinks.Should().BeEmpty();
    }

    [Fact]
    public async Task ParentId_flows_through_repository_backlog_and_board_queries()
    {
        using var fx = new CatalogDbFixture();
        var ownerId = Guid.NewGuid();
        var repo = ProjectRepository.Create("Repo", "repo", "", ownerId);
        var backlog = Backlog.Create(repo.Id, "Backlog", "");
        var board = Board.Create(repo.Id, "Board", "", new[]
        {
            new BoardColumn("todo", "To Do", 0, null)
        });

        var epic = WorkItem.Create(repo.Id, backlog.Id, WorkItemType.Epic, "Epic", "", "todo", WorkItemPriority.Medium, null, null, 0);
        var story = WorkItem.Create(repo.Id, backlog.Id, WorkItemType.Story, "Story", "", "todo", WorkItemPriority.Medium, null, null, 1);
        story.SetParent(epic.Id, WorkItemType.Epic);

        fx.Db.ScrumRepositories.Add(repo);
        fx.Db.ScrumBacklogs.Add(backlog);
        fx.Db.ScrumBoards.Add(board);
        fx.Db.ScrumWorkItems.AddRange(epic, story);
        await fx.Db.SaveChangesAsync();

        var repoItemsHandler = new GetWorkItemsForRepositoryHandler(fx.ReadOnly);
        var repoItems = await repoItemsHandler.Handle(new GetWorkItemsForRepositoryQuery(repo.Id, ownerId, IsAdmin: false), CancellationToken.None);
        repoItems.Items.Should().ContainSingle(i => i.Id == story.Id && i.ParentId == epic.Id);

        var backlogItemsHandler = new Catalog.Application.Scrum.Backlogs.Queries.GetBacklogItemsHandler(fx.ReadOnly);
        var backlogItems = await backlogItemsHandler.Handle(new Catalog.Application.Scrum.Backlogs.Queries.GetBacklogItemsQuery(backlog.Id, ownerId, IsAdmin: false), CancellationToken.None);
        backlogItems.Items.Should().ContainSingle(i => i.Id == story.Id && i.ParentId == epic.Id);

        var boardHandler = new Catalog.Application.Scrum.Boards.Queries.GetBoardByIdHandler(fx.ReadOnly);
        var boardDetail = await boardHandler.Handle(new Catalog.Application.Scrum.Boards.Queries.GetBoardByIdQuery(board.Id, ownerId, IsAdmin: false), CancellationToken.None);
        boardDetail.Should().NotBeNull();
        boardDetail!.Columns.SelectMany(c => c.Items).Should().Contain(i => i.Id == story.Id && i.ParentId == epic.Id);
    }
}
