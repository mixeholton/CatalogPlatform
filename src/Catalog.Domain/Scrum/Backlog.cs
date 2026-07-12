using Catalog.Domain.Common;
using Catalog.Domain.Scrum.Events;

namespace Catalog.Domain.Scrum;

public sealed class Backlog : AggregateRoot
{
    public Guid Id { get; private set; }
    public Guid RepositoryId { get; private set; }
    public string Name { get; private set; } = default!;
    public string Description { get; private set; } = default!;
    public DateTime CreatedUtc { get; private set; }

    private Backlog() { } // EF

    public static Backlog Create(Guid repositoryId, string name, string description)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Name is required.");
        if (name.Length > 200)
            throw new DomainException("Name must be 200 characters or fewer.");

        var backlog = new Backlog
        {
            Id = Guid.NewGuid(),
            RepositoryId = repositoryId,
            Name = name.Trim(),
            Description = description?.Trim() ?? string.Empty,
            CreatedUtc = DateTime.UtcNow
        };

        backlog.Raise(new BacklogCreated(backlog.Id, backlog.RepositoryId, backlog.Name));
        return backlog;
    }

    public void UpdateDetails(string name, string description)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Name is required.");
        if (name.Length > 200)
            throw new DomainException("Name must be 200 characters or fewer.");

        Name = name.Trim();
        Description = description?.Trim() ?? string.Empty;
    }
}
