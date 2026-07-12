using Catalog.Application.Common;
using Catalog.Domain.Scrum.Events;
using MediatR;

namespace Catalog.Application.Scrum.Notifications;

public sealed class WorkItemCreatedMailHandler : INotificationHandler<DomainEventNotification<WorkItemCreated>>
{
    private readonly IWorkItemChangeMailer _mailer;
    public WorkItemCreatedMailHandler(IWorkItemChangeMailer mailer) => _mailer = mailer;

    public Task Handle(DomainEventNotification<WorkItemCreated> notification, CancellationToken ct)
        => _mailer.NotifyAsync(notification.DomainEvent.WorkItemId, $"A new {notification.DomainEvent.Title} was created.", ct);
}

public sealed class WorkItemUpdatedMailHandler : INotificationHandler<DomainEventNotification<WorkItemUpdated>>
{
    private readonly IWorkItemChangeMailer _mailer;
    public WorkItemUpdatedMailHandler(IWorkItemChangeMailer mailer) => _mailer = mailer;

    public Task Handle(DomainEventNotification<WorkItemUpdated> notification, CancellationToken ct)
        => _mailer.NotifyAsync(notification.DomainEvent.WorkItemId, "Work item details were updated.", ct);
}

public sealed class WorkItemMovedMailHandler : INotificationHandler<DomainEventNotification<WorkItemMoved>>
{
    private readonly IWorkItemChangeMailer _mailer;
    public WorkItemMovedMailHandler(IWorkItemChangeMailer mailer) => _mailer = mailer;

    public Task Handle(DomainEventNotification<WorkItemMoved> notification, CancellationToken ct)
        => _mailer.NotifyAsync(notification.DomainEvent.WorkItemId,
            $"Status changed from {notification.DomainEvent.OldStatus} to {notification.DomainEvent.NewStatus}.", ct);
}

public sealed class WorkItemReparentedMailHandler : INotificationHandler<DomainEventNotification<WorkItemReparented>>
{
    private readonly IWorkItemChangeMailer _mailer;
    public WorkItemReparentedMailHandler(IWorkItemChangeMailer mailer) => _mailer = mailer;

    public Task Handle(DomainEventNotification<WorkItemReparented> notification, CancellationToken ct)
        => _mailer.NotifyAsync(notification.DomainEvent.WorkItemId, "The item's parent changed.", ct);
}

public sealed class WorkItemProgressChangedMailHandler : INotificationHandler<DomainEventNotification<WorkItemProgressChanged>>
{
    private readonly IWorkItemChangeMailer _mailer;
    public WorkItemProgressChangedMailHandler(IWorkItemChangeMailer mailer) => _mailer = mailer;

    public Task Handle(DomainEventNotification<WorkItemProgressChanged> notification, CancellationToken ct)
        => _mailer.NotifyAsync(notification.DomainEvent.WorkItemId,
            $"Progress updated to {notification.DomainEvent.PercentComplete}%.", ct);
}

public sealed class WorkItemScheduleChangedMailHandler : INotificationHandler<DomainEventNotification<WorkItemScheduleChanged>>
{
    private readonly IWorkItemChangeMailer _mailer;
    public WorkItemScheduleChangedMailHandler(IWorkItemChangeMailer mailer) => _mailer = mailer;

    public Task Handle(DomainEventNotification<WorkItemScheduleChanged> notification, CancellationToken ct)
        => _mailer.NotifyAsync(notification.DomainEvent.WorkItemId, "Scheduled dates changed.", ct);
}

public sealed class WorkItemSprintChangedMailHandler : INotificationHandler<DomainEventNotification<WorkItemSprintChanged>>
{
    private readonly IWorkItemChangeMailer _mailer;
    public WorkItemSprintChangedMailHandler(IWorkItemChangeMailer mailer) => _mailer = mailer;

    public Task Handle(DomainEventNotification<WorkItemSprintChanged> notification, CancellationToken ct)
        => _mailer.NotifyAsync(notification.DomainEvent.WorkItemId, "Sprint assignment changed.", ct);
}

public sealed class WorkItemCommitLinkedMailHandler : INotificationHandler<DomainEventNotification<WorkItemCommitLinked>>
{
    private readonly IWorkItemChangeMailer _mailer;
    public WorkItemCommitLinkedMailHandler(IWorkItemChangeMailer mailer) => _mailer = mailer;

    public Task Handle(DomainEventNotification<WorkItemCommitLinked> notification, CancellationToken ct)
        => _mailer.NotifyAsync(notification.DomainEvent.WorkItemId, $"Commit {notification.DomainEvent.Sha} was linked.", ct);
}

public sealed class WorkItemDependencyAddedMailHandler : INotificationHandler<DomainEventNotification<WorkItemDependencyAdded>>
{
    private readonly IWorkItemChangeMailer _mailer;
    public WorkItemDependencyAddedMailHandler(IWorkItemChangeMailer mailer) => _mailer = mailer;

    public Task Handle(DomainEventNotification<WorkItemDependencyAdded> notification, CancellationToken ct)
        => _mailer.NotifyAsync(notification.DomainEvent.WorkItemId, "A new dependency was added.", ct);
}
