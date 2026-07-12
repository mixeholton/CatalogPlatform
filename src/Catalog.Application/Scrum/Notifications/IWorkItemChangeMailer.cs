namespace Catalog.Application.Scrum.Notifications;

public interface IWorkItemChangeMailer
{
    Task NotifyAsync(Guid workItemId, string changeSummary, CancellationToken ct = default);
}
