using Catalog.Application.Common;
using Catalog.Application.Email;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Application.Scrum.Notifications;

public sealed class WorkItemChangeMailer : IWorkItemChangeMailer
{
    private readonly IReadOnlyDbContext _db;
    private readonly IUserLookupService _users;
    private readonly IEmailSender _email;

    public WorkItemChangeMailer(IReadOnlyDbContext db, IUserLookupService users, IEmailSender email)
        => (_db, _users, _email) = (db, users, email);

    public async Task NotifyAsync(Guid workItemId, string changeSummary, CancellationToken ct = default)
    {
        var item = await _db.ScrumWorkItems.FirstOrDefaultAsync(x => x.Id == workItemId, ct);
        if (item is null) return;

        var repo = await _db.ScrumRepositories.FirstOrDefaultAsync(x => x.Id == item.RepositoryId, ct);
        if (repo is null) return;

        var recipients = new HashSet<Guid>();
        if (item.AssigneeUserId.HasValue) recipients.Add(item.AssigneeUserId.Value);
        recipients.Add(repo.OwnerUserId);

        foreach (var userId in recipients)
        {
            var email = await _users.GetEmailAsync(userId, ct);
            if (!string.IsNullOrWhiteSpace(email))
                await _email.SendAsync(email, $"[{repo.Name}] {item.Title}", changeSummary, ct);
        }
    }
}
