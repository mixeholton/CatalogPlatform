using Catalog.Domain.Common;
using Catalog.Domain.Scrum;
using Catalog.Domain.Scrum.Events;
using FluentAssertions;
using Xunit;

namespace Catalog.UnitTests.Domain.Scrum;

public class ProjectRepositoryTests
{
    [Fact]
    public void Create_with_valid_input_returns_repository_and_raises_RepositoryCreated()
    {
        var ownerId = Guid.NewGuid();

        var repo = ProjectRepository.Create("Marketing Site", "Marketing-Site", "  Some description  ", ownerId);

        repo.Id.Should().NotBeEmpty();
        repo.Name.Should().Be("Marketing Site");
        repo.Key.Should().Be("marketing-site");
        repo.Description.Should().Be("Some description");
        repo.OwnerUserId.Should().Be(ownerId);
        repo.DomainEvents.Should().ContainSingle(e => e is RepositoryCreated);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Create_throws_for_blank_name(string? name)
    {
        Action act = () => ProjectRepository.Create(name!, "key", "", Guid.NewGuid());
        act.Should().Throw<DomainException>().WithMessage("*Name*");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Create_throws_for_blank_key(string? key)
    {
        Action act = () => ProjectRepository.Create("Name", key!, "", Guid.NewGuid());
        act.Should().Throw<DomainException>().WithMessage("*Key*");
    }

    [Fact]
    public void UpdateDetails_updates_name_and_description()
    {
        var repo = ProjectRepository.Create("Name", "key", "desc", Guid.NewGuid());

        repo.UpdateDetails("New Name", "New description");

        repo.Name.Should().Be("New Name");
        repo.Description.Should().Be("New description");
        repo.UpdatedUtc.Should().NotBeNull();
    }

    [Fact]
    public void UpdateDetails_throws_for_blank_name()
    {
        var repo = ProjectRepository.Create("Name", "key", "desc", Guid.NewGuid());

        Action act = () => repo.UpdateDetails("", "desc");

        act.Should().Throw<DomainException>().WithMessage("*Name*");
    }

    [Fact]
    public void EnsureOwnedBy_allows_owner()
    {
        var ownerId = Guid.NewGuid();
        var repo = ProjectRepository.Create("Name", "key", "desc", ownerId);

        Action act = () => repo.EnsureOwnedBy(ownerId, Array.Empty<string>());

        act.Should().NotThrow();
    }

    [Fact]
    public void EnsureOwnedBy_allows_admin_role()
    {
        var repo = ProjectRepository.Create("Name", "key", "desc", Guid.NewGuid());

        Action act = () => repo.EnsureOwnedBy(Guid.NewGuid(), new[] { "Admin" });

        act.Should().NotThrow();
    }

    [Fact]
    public void EnsureOwnedBy_throws_for_other_users()
    {
        var repo = ProjectRepository.Create("Name", "key", "desc", Guid.NewGuid());

        Action act = () => repo.EnsureOwnedBy(Guid.NewGuid(), new[] { "User" });

        act.Should().Throw<UnauthorizedAccessException>();
    }
}
