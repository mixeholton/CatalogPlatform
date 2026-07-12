using Catalog.Application.Common;
using Catalog.Domain.Scrum;
using Catalog.Domain.Scrum.Events;
using Catalog.Infrastructure.Persistence;
using FluentAssertions;
using MediatR;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Catalog.UnitTests.Integration.Scrum;

public class DomainEventDispatchTests
{
    private sealed class FakeServiceProvider : IServiceProvider
    {
        private readonly Dictionary<Type, object> _services = new();

        public void Register<TService>(TService instance) where TService : notnull
            => _services[typeof(TService)] = instance;

        public object? GetService(Type serviceType)
        {
            if (_services.TryGetValue(serviceType, out var instance))
                return instance;

            if (serviceType.IsGenericType && serviceType.GetGenericTypeDefinition() == typeof(IEnumerable<>))
            {
                var itemType = serviceType.GetGenericArguments()[0];
                if (_services.TryGetValue(itemType, out var single))
                {
                    var array = Array.CreateInstance(itemType, 1);
                    array.SetValue(single, 0);
                    return array;
                }

                return Array.CreateInstance(itemType, 0);
            }

            return null;
        }
    }

    private sealed class RecordingWorkItemCreatedHandler : INotificationHandler<DomainEventNotification<WorkItemCreated>>
    {
        public List<WorkItemCreated> Received { get; } = new();

        public Task Handle(DomainEventNotification<WorkItemCreated> notification, CancellationToken ct)
        {
            Received.Add(notification.DomainEvent);
            return Task.CompletedTask;
        }
    }

    [Fact]
    public async Task SaveChangesAsync_publishes_domain_events_raised_by_aggregates()
    {
        var handler = new RecordingWorkItemCreatedHandler();
        var provider = new FakeServiceProvider();
        provider.Register<INotificationHandler<DomainEventNotification<WorkItemCreated>>>(handler);
        var publisher = new Mediator(provider);

        using var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();

        var options = new DbContextOptionsBuilder<CatalogDbContext>()
            .UseSqlite(connection)
            .Options;

        using var db = new CatalogDbContext(options, publisher);
        db.Database.EnsureCreated();

        var repo = ProjectRepository.Create("Repo", "repo", "", Guid.NewGuid());
        var item = WorkItem.Create(repo.Id, null, WorkItemType.Task, "Write tests", "", "todo", WorkItemPriority.Medium, null, null, 0);

        db.ScrumRepositories.Add(repo);
        db.ScrumWorkItems.Add(item);

        await db.SaveChangesAsync();

        handler.Received.Should().ContainSingle(e => e.WorkItemId == item.Id && e.Title == "Write tests");
        item.DomainEvents.Should().BeEmpty();
    }
}
