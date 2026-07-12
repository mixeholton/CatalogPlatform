using Catalog.Domain.Common;
using MediatR;

namespace Catalog.Application.Common;

public sealed class DomainEventNotification<TEvent> : INotification where TEvent : IDomainEvent
{
    public TEvent DomainEvent { get; }

    public DomainEventNotification(TEvent domainEvent) => DomainEvent = domainEvent;
}
