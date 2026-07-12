using Catalog.Application.Common;
using Catalog.Application.Email;
using Catalog.Application.Scrum.Notifications;
using Catalog.Domain.Scrum;
using Catalog.UnitTests.Integration;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Catalog.UnitTests.Application.Scrum.Notifications;

public class WorkItemChangeMailerTests
{
    [Fact]
    public async Task NotifyAsync_emails_assignee_and_owner_when_both_have_addresses()
    {
        using var fx = new CatalogDbFixture();
        var ownerId = Guid.NewGuid();
        var assigneeId = Guid.NewGuid();
        var repo = ProjectRepository.Create("Repo", "repo", "", ownerId);
        var item = WorkItem.Create(repo.Id, null, WorkItemType.Task, "Task", "", "todo", WorkItemPriority.Medium, null, assigneeId, 0);

        fx.Db.ScrumRepositories.Add(repo);
        fx.Db.ScrumWorkItems.Add(item);
        await fx.Db.SaveChangesAsync();

        var users = Substitute.For<IUserLookupService>();
        users.GetEmailAsync(ownerId, Arg.Any<CancellationToken>()).Returns("owner@example.com");
        users.GetEmailAsync(assigneeId, Arg.Any<CancellationToken>()).Returns("assignee@example.com");

        var email = Substitute.For<IEmailSender>();

        var sut = new WorkItemChangeMailer(fx.ReadOnly, users, email);

        await sut.NotifyAsync(item.Id, "Progress updated to 50%.");

        await email.Received(1).SendAsync("owner@example.com", $"[{repo.Name}] {item.Title}", "Progress updated to 50%.", Arg.Any<CancellationToken>());
        await email.Received(1).SendAsync("assignee@example.com", $"[{repo.Name}] {item.Title}", "Progress updated to 50%.", Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task NotifyAsync_skips_recipients_without_an_email_address()
    {
        using var fx = new CatalogDbFixture();
        var ownerId = Guid.NewGuid();
        var assigneeId = Guid.NewGuid();
        var repo = ProjectRepository.Create("Repo", "repo", "", ownerId);
        var item = WorkItem.Create(repo.Id, null, WorkItemType.Task, "Task", "", "todo", WorkItemPriority.Medium, null, assigneeId, 0);

        fx.Db.ScrumRepositories.Add(repo);
        fx.Db.ScrumWorkItems.Add(item);
        await fx.Db.SaveChangesAsync();

        var users = Substitute.For<IUserLookupService>();
        users.GetEmailAsync(ownerId, Arg.Any<CancellationToken>()).Returns("owner@example.com");
        users.GetEmailAsync(assigneeId, Arg.Any<CancellationToken>()).Returns((string?)null);

        var email = Substitute.For<IEmailSender>();

        var sut = new WorkItemChangeMailer(fx.ReadOnly, users, email);

        await sut.NotifyAsync(item.Id, "Work item details were updated.");

        await email.Received(1).SendAsync("owner@example.com", Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>());
        await email.DidNotReceive().SendAsync(Arg.Is<string>(s => s != "owner@example.com"), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task NotifyAsync_sends_once_when_assignee_is_the_owner()
    {
        using var fx = new CatalogDbFixture();
        var ownerId = Guid.NewGuid();
        var repo = ProjectRepository.Create("Repo", "repo", "", ownerId);
        var item = WorkItem.Create(repo.Id, null, WorkItemType.Task, "Task", "", "todo", WorkItemPriority.Medium, null, ownerId, 0);

        fx.Db.ScrumRepositories.Add(repo);
        fx.Db.ScrumWorkItems.Add(item);
        await fx.Db.SaveChangesAsync();

        var users = Substitute.For<IUserLookupService>();
        users.GetEmailAsync(ownerId, Arg.Any<CancellationToken>()).Returns("owner@example.com");

        var email = Substitute.For<IEmailSender>();

        var sut = new WorkItemChangeMailer(fx.ReadOnly, users, email);

        await sut.NotifyAsync(item.Id, "Work item details were updated.");

        await email.Received(1).SendAsync("owner@example.com", Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task NotifyAsync_is_noop_when_work_item_missing()
    {
        using var fx = new CatalogDbFixture();
        var users = Substitute.For<IUserLookupService>();
        var email = Substitute.For<IEmailSender>();

        var sut = new WorkItemChangeMailer(fx.ReadOnly, users, email);

        await sut.NotifyAsync(Guid.NewGuid(), "irrelevant");

        await email.DidNotReceive().SendAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>());
    }
}
