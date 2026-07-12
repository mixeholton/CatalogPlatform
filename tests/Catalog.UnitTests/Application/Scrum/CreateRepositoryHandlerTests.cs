using Catalog.Application.Common;
using Catalog.Application.Scrum.Repositories.Commands;
using Catalog.Domain.Common;
using Catalog.Domain.Scrum;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Catalog.UnitTests.Application.Scrum;

public class CreateRepositoryHandlerTests
{
    private readonly IProjectRepositoryStore _repos = Substitute.For<IProjectRepositoryStore>();
    private readonly IUnitOfWork _uow = Substitute.For<IUnitOfWork>();

    [Fact]
    public async Task Handle_persists_repository_and_raises_RepositoryCreated()
    {
        _repos.ExistsWithKeyAsync(Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns(false);

        var sut = new CreateRepositoryHandler(_repos, _uow);
        var ownerId = Guid.NewGuid();
        var cmd = new CreateRepositoryCommand("Marketing Site", "Marketing-Site", "desc", ownerId);

        var id = await sut.Handle(cmd, CancellationToken.None);

        id.Should().NotBeEmpty();
        await _repos.Received(1).AddAsync(
            Arg.Is<ProjectRepository>(r => r.Name == "Marketing Site" && r.Key == "marketing-site" && r.OwnerUserId == ownerId),
            Arg.Any<CancellationToken>());
        await _uow.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_throws_DomainException_when_key_already_exists()
    {
        _repos.ExistsWithKeyAsync(Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns(true);

        var sut = new CreateRepositoryHandler(_repos, _uow);
        var cmd = new CreateRepositoryCommand("Marketing Site", "marketing-site", "desc", Guid.NewGuid());

        Func<Task> act = async () => await sut.Handle(cmd, CancellationToken.None);

        await act.Should().ThrowAsync<DomainException>();
        await _repos.DidNotReceive().AddAsync(Arg.Any<ProjectRepository>(), Arg.Any<CancellationToken>());
        await _uow.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}
