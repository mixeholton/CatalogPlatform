using Catalog.Application.Scrum.Repositories.Queries;
using Catalog.Domain.Scrum;
using FluentAssertions;
using Xunit;

namespace Catalog.UnitTests.Integration.Scrum;

public class RepositoryQueriesTests
{
    [Fact]
    public async Task GetRepositories_only_returns_own_repositories_for_non_admin()
    {
        using var fx = new CatalogDbFixture();

        var ownerA = Guid.NewGuid();
        var ownerB = Guid.NewGuid();

        fx.Db.ScrumRepositories.AddRange(
            ProjectRepository.Create("Alpha", "alpha", "", ownerA),
            ProjectRepository.Create("Beta", "beta", "", ownerA),
            ProjectRepository.Create("Gamma", "gamma", "", ownerB)
        );
        await fx.Db.SaveChangesAsync();

        var handler = new GetRepositoriesHandler(fx.ReadOnly);

        var result = await handler.Handle(new GetRepositoriesQuery(ownerA, IsAdmin: false), CancellationToken.None);

        result.TotalCount.Should().Be(2);
        result.Items.Select(r => r.Name).Should().BeEquivalentTo("Alpha", "Beta");
    }

    [Fact]
    public async Task GetRepositories_admin_without_AllUsers_only_sees_own()
    {
        using var fx = new CatalogDbFixture();

        var ownerA = Guid.NewGuid();
        var admin = Guid.NewGuid();

        fx.Db.ScrumRepositories.AddRange(
            ProjectRepository.Create("Alpha", "alpha", "", ownerA),
            ProjectRepository.Create("AdminRepo", "admin-repo", "", admin)
        );
        await fx.Db.SaveChangesAsync();

        var handler = new GetRepositoriesHandler(fx.ReadOnly);

        var result = await handler.Handle(new GetRepositoriesQuery(admin, IsAdmin: true, AllUsers: false), CancellationToken.None);

        result.TotalCount.Should().Be(1);
        result.Items.Should().ContainSingle(r => r.Name == "AdminRepo");
    }

    [Fact]
    public async Task GetRepositories_admin_with_AllUsers_sees_everything()
    {
        using var fx = new CatalogDbFixture();

        var ownerA = Guid.NewGuid();
        var admin = Guid.NewGuid();

        fx.Db.ScrumRepositories.AddRange(
            ProjectRepository.Create("Alpha", "alpha", "", ownerA),
            ProjectRepository.Create("AdminRepo", "admin-repo", "", admin)
        );
        await fx.Db.SaveChangesAsync();

        var handler = new GetRepositoriesHandler(fx.ReadOnly);

        var result = await handler.Handle(new GetRepositoriesQuery(admin, IsAdmin: true, AllUsers: true), CancellationToken.None);

        result.TotalCount.Should().Be(2);
    }

    [Fact]
    public async Task GetRepositories_filters_by_search_on_name_and_key()
    {
        using var fx = new CatalogDbFixture();

        var owner = Guid.NewGuid();
        fx.Db.ScrumRepositories.AddRange(
            ProjectRepository.Create("Marketing Site", "marketing-site", "", owner),
            ProjectRepository.Create("Internal Tools", "internal-tools", "", owner)
        );
        await fx.Db.SaveChangesAsync();

        var handler = new GetRepositoriesHandler(fx.ReadOnly);

        var result = await handler.Handle(new GetRepositoriesQuery(owner, IsAdmin: false, Search: "marketing"), CancellationToken.None);

        result.Items.Should().ContainSingle(r => r.Name == "Marketing Site");
    }

    [Fact]
    public async Task GetRepositories_sorts_by_name_descending()
    {
        using var fx = new CatalogDbFixture();

        var owner = Guid.NewGuid();
        fx.Db.ScrumRepositories.AddRange(
            ProjectRepository.Create("Alpha", "alpha", "", owner),
            ProjectRepository.Create("Beta", "beta", "", owner)
        );
        await fx.Db.SaveChangesAsync();

        var handler = new GetRepositoriesHandler(fx.ReadOnly);

        var result = await handler.Handle(new GetRepositoriesQuery(owner, IsAdmin: false, Sort: "name-desc"), CancellationToken.None);

        result.Items.Select(r => r.Name).Should().ContainInOrder("Beta", "Alpha");
    }
}
