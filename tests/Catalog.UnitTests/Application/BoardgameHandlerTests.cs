using Catalog.Application.Boardgames.Commands;
using Catalog.Application.Common;
using Catalog.Domain.Boardgames;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Catalog.UnitTests.Application;

public class BoardgameHandlerTests
{
    private readonly IBoardgameRepository _repo = Substitute.For<IBoardgameRepository>();
    private readonly IUnitOfWork _uow = Substitute.For<IUnitOfWork>();

    [Fact]
    public async Task CreateBoardgame_persists_and_returns_new_id()
    {
        var sut = new CreateBoardgameHandler(_repo, _uow);
        var cmd = new CreateBoardgameCommand(
            "Test Game", "A test.", 2, 4, 60, 25m, "EUR", "Designer", "Publisher");

        var id = await sut.Handle(cmd, CancellationToken.None);

        id.Should().NotBeEmpty();
        await _repo.Received(1).AddAsync(Arg.Is<Boardgame>(b => b.Title == "Test Game"), Arg.Any<CancellationToken>());
        await _uow.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task UpdateBoardgame_throws_when_not_found()
    {
        _repo.GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
             .Returns((Boardgame?)null);

        var sut = new UpdateBoardgameHandler(_repo, _uow);
        var cmd = new UpdateBoardgameCommand(
            Guid.NewGuid(), "Title", "Desc", 2, 4, 60, null, null);

        Func<Task> act = async () => await sut.Handle(cmd, CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>();
        await _uow.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DeleteBoardgame_is_idempotent_when_not_found()
    {
        _repo.GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
             .Returns((Boardgame?)null);

        var sut = new DeleteBoardgameHandler(_repo, _uow);
        Func<Task> act = async () => await sut.Handle(new DeleteBoardgameCommand(Guid.NewGuid()), CancellationToken.None);

        // Should not throw; nothing to remove → no-op.
        await act.Should().NotThrowAsync();
        _repo.DidNotReceive().Remove(Arg.Any<Boardgame>());
        await _uow.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}
