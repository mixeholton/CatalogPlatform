using Catalog.Application.Scrum.Backlogs.Queries;
using Catalog.Application.Scrum.Boards.Queries;
using Catalog.Application.Scrum.Sprints.Queries;
using Catalog.Application.Scrum.WorkItems.Queries;
using Catalog.Domain.Scrum;
using FluentAssertions;
using Xunit;

namespace Catalog.UnitTests.Integration.Scrum;

public class SprintAndTimelineQueriesTests
{
    [Fact]
    public async Task GetSprintsForRepository_returns_sprints_ordered_by_start_date()
    {
        using var fx = new CatalogDbFixture();
        var ownerId = Guid.NewGuid();
        var repo = ProjectRepository.Create("Repo", "repo", "", ownerId);
        var start = DateTime.UtcNow.Date;

        var sprint1 = Sprint.Create(repo.Id, "Sprint 1", "Goal 1", start, start.AddDays(14));
        var sprint2 = Sprint.Create(repo.Id, "Sprint 2", "Goal 2", start.AddDays(14), start.AddDays(28));

        fx.Db.ScrumRepositories.Add(repo);
        fx.Db.ScrumSprints.AddRange(sprint2, sprint1);
        await fx.Db.SaveChangesAsync();

        var handler = new GetSprintsForRepositoryHandler(fx.ReadOnly);
        var sprints = await handler.Handle(new GetSprintsForRepositoryQuery(repo.Id, ownerId, IsAdmin: false), CancellationToken.None);

        sprints.Should().HaveCount(2);
        sprints[0].Id.Should().Be(sprint1.Id);
        sprints[1].Id.Should().Be(sprint2.Id);
    }

    [Fact]
    public async Task GetSprintsForRepository_returns_empty_for_non_owner_non_admin()
    {
        using var fx = new CatalogDbFixture();
        var repo = ProjectRepository.Create("Repo", "repo", "", Guid.NewGuid());
        var start = DateTime.UtcNow.Date;
        var sprint = Sprint.Create(repo.Id, "Sprint 1", "Goal", start, start.AddDays(14));

        fx.Db.ScrumRepositories.Add(repo);
        fx.Db.ScrumSprints.Add(sprint);
        await fx.Db.SaveChangesAsync();

        var handler = new GetSprintsForRepositoryHandler(fx.ReadOnly);
        var sprints = await handler.Handle(new GetSprintsForRepositoryQuery(repo.Id, Guid.NewGuid(), IsAdmin: false), CancellationToken.None);

        sprints.Should().BeEmpty();
    }

    [Fact]
    public async Task Timeline_fields_and_dependencies_flow_through_repository_backlog_and_board_queries()
    {
        using var fx = new CatalogDbFixture();
        var ownerId = Guid.NewGuid();
        var repo = ProjectRepository.Create("Repo", "repo", "", ownerId);
        var backlog = Backlog.Create(repo.Id, "Backlog", "");
        var board = Board.Create(repo.Id, "Board", "", new[]
        {
            new BoardColumn("todo", "To Do", 0, null)
        });

        var start = DateTime.UtcNow.Date;
        var sprint = Sprint.Create(repo.Id, "Sprint 1", "Ship it", start, start.AddDays(14));

        var story = WorkItem.Create(repo.Id, backlog.Id, WorkItemType.Story, "Story", "", "todo", WorkItemPriority.Medium, null, null, 0);
        var task = WorkItem.Create(repo.Id, backlog.Id, WorkItemType.Task, "Task", "", "todo", WorkItemPriority.Medium, null, null, 1);

        story.SetSprint(sprint.Id);
        story.SetSchedule(start, start.AddDays(5));
        story.SetPercentComplete(40);

        task.SetSprint(sprint.Id);
        task.SetPercentComplete(10);
        task.AddDependency(story.Id, ownerId);

        fx.Db.ScrumRepositories.Add(repo);
        fx.Db.ScrumBacklogs.Add(backlog);
        fx.Db.ScrumBoards.Add(board);
        fx.Db.ScrumSprints.Add(sprint);
        fx.Db.ScrumWorkItems.AddRange(story, task);
        await fx.Db.SaveChangesAsync();

        var repoItemsHandler = new GetWorkItemsForRepositoryHandler(fx.ReadOnly);
        var repoItems = await repoItemsHandler.Handle(new GetWorkItemsForRepositoryQuery(repo.Id, ownerId, IsAdmin: false), CancellationToken.None);

        var storyDto = repoItems.Items.Single(i => i.Id == story.Id);
        storyDto.PercentComplete.Should().Be(40);
        storyDto.StartDateUtc.Should().Be(start);
        storyDto.DueDateUtc.Should().Be(start.AddDays(5));
        storyDto.SprintId.Should().Be(sprint.Id);

        var taskDto = repoItems.Items.Single(i => i.Id == task.Id);
        taskDto.PercentComplete.Should().Be(10);
        taskDto.SprintId.Should().Be(sprint.Id);
        taskDto.DependsOnIds.Should().ContainSingle(id => id == story.Id);

        var backlogItemsHandler = new GetBacklogItemsHandler(fx.ReadOnly);
        var backlogItems = await backlogItemsHandler.Handle(new GetBacklogItemsQuery(backlog.Id, ownerId, IsAdmin: false), CancellationToken.None);

        backlogItems.Items.Should().ContainSingle(i => i.Id == story.Id && i.PercentComplete == 40 && i.SprintId == sprint.Id);
        backlogItems.Items.Should().ContainSingle(i => i.Id == task.Id && i.DependsOnIds.Contains(story.Id));

        var boardHandler = new GetBoardByIdHandler(fx.ReadOnly);
        var boardDetail = await boardHandler.Handle(new GetBoardByIdQuery(board.Id, ownerId, IsAdmin: false), CancellationToken.None);

        var boardItems = boardDetail!.Columns.SelectMany(c => c.Items).ToList();
        boardItems.Should().ContainSingle(i => i.Id == story.Id && i.PercentComplete == 40 && i.SprintId == sprint.Id);
        boardItems.Should().ContainSingle(i => i.Id == task.Id && i.DependsOnIds.Contains(story.Id));
    }

    [Fact]
    public async Task GetWorkItemById_returns_dependencies_with_titles_and_statuses()
    {
        using var fx = new CatalogDbFixture();
        var ownerId = Guid.NewGuid();
        var repo = ProjectRepository.Create("Repo", "repo", "", ownerId);

        var story = WorkItem.Create(repo.Id, null, WorkItemType.Story, "Story", "", "todo", WorkItemPriority.Medium, null, null, 0);
        var task = WorkItem.Create(repo.Id, null, WorkItemType.Task, "Task", "", "in-progress", WorkItemPriority.Medium, null, null, 1);

        var depId = task.AddDependency(story.Id, ownerId);

        fx.Db.ScrumRepositories.Add(repo);
        fx.Db.ScrumWorkItems.AddRange(story, task);
        await fx.Db.SaveChangesAsync();

        var handler = new GetWorkItemByIdHandler(fx.ReadOnly);
        var detail = await handler.Handle(new GetWorkItemByIdQuery(task.Id, ownerId, IsAdmin: false), CancellationToken.None);

        detail.Should().NotBeNull();
        detail!.Dependencies.Should().ContainSingle(d =>
            d.Id == depId &&
            d.DependsOnWorkItemId == story.Id &&
            d.DependsOnTitle == "Story" &&
            d.DependsOnStatus == "todo");
    }
}
