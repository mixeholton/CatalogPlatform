using Catalog.Application.Scrum.Boards.Queries;
using Catalog.Domain.Scrum;
using FluentAssertions;
using Xunit;

namespace Catalog.UnitTests.Integration.Scrum;

public class BoardQueriesTests
{
    private static (CatalogDbFixture fx, Guid ownerId, Board board) SeedBoard()
    {
        var fx = new CatalogDbFixture();
        var ownerId = Guid.NewGuid();

        var repo = ProjectRepository.Create("Repo", "repo", "", ownerId);
        var columns = new List<BoardColumn>
        {
            new("todo", "To Do", 0),
            new("in-progress", "In Progress", 1, 3),
            new("done", "Done", 2)
        };
        var board = Board.Create(repo.Id, "Sprint Board", "", columns);

        var item1 = WorkItem.Create(repo.Id, null, WorkItemType.Story, "Story A", "", "todo", WorkItemPriority.Low, null, null, 0);
        var item2 = WorkItem.Create(repo.Id, null, WorkItemType.Bug, "Bug B", "", "in-progress", WorkItemPriority.High, null, null, 0);
        var item3 = WorkItem.Create(repo.Id, null, WorkItemType.Task, "Task C", "", "done", WorkItemPriority.Medium, null, null, 0);

        fx.Db.ScrumRepositories.Add(repo);
        fx.Db.ScrumBoards.Add(board);
        fx.Db.ScrumWorkItems.AddRange(item1, item2, item3);
        fx.Db.SaveChanges();

        return (fx, ownerId, board);
    }

    [Fact]
    public async Task GetBoardById_groups_items_by_column()
    {
        var (fx, ownerId, board) = SeedBoard();
        using (fx)
        {
            var handler = new GetBoardByIdHandler(fx.ReadOnly);

            var result = await handler.Handle(new GetBoardByIdQuery(board.Id, ownerId, IsAdmin: false), CancellationToken.None);

            result.Should().NotBeNull();
            result!.Columns.Should().HaveCount(3);
            result.Columns.Single(c => c.Key == "todo").Items.Should().ContainSingle(i => i.Title == "Story A");
            result.Columns.Single(c => c.Key == "in-progress").Items.Should().ContainSingle(i => i.Title == "Bug B");
            result.Columns.Single(c => c.Key == "done").Items.Should().ContainSingle(i => i.Title == "Task C");
        }
    }

    [Fact]
    public async Task GetBoardById_filters_items_by_type()
    {
        var (fx, ownerId, board) = SeedBoard();
        using (fx)
        {
            var handler = new GetBoardByIdHandler(fx.ReadOnly);

            var result = await handler.Handle(new GetBoardByIdQuery(board.Id, ownerId, IsAdmin: false, Type: "Bug"), CancellationToken.None);

            result.Should().NotBeNull();
            result!.Columns.SelectMany(c => c.Items).Should().ContainSingle(i => i.Title == "Bug B");
            result.Columns.Single(c => c.Key == "todo").Items.Should().BeEmpty();
        }
    }

    [Fact]
    public async Task GetBoardById_returns_null_for_non_owner_non_admin()
    {
        var (fx, _, board) = SeedBoard();
        using (fx)
        {
            var handler = new GetBoardByIdHandler(fx.ReadOnly);

            var result = await handler.Handle(new GetBoardByIdQuery(board.Id, Guid.NewGuid(), IsAdmin: false), CancellationToken.None);

            result.Should().BeNull();
        }
    }

    [Fact]
    public async Task GetBoardById_returns_null_when_missing()
    {
        using var fx = new CatalogDbFixture();
        var handler = new GetBoardByIdHandler(fx.ReadOnly);

        var result = await handler.Handle(new GetBoardByIdQuery(Guid.NewGuid(), Guid.NewGuid(), IsAdmin: false), CancellationToken.None);

        result.Should().BeNull();
    }
}
