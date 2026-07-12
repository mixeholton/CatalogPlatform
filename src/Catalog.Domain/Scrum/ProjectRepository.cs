using Catalog.Domain.Common;
using Catalog.Domain.Scrum.Events;

namespace Catalog.Domain.Scrum;

public sealed class ProjectRepository : AggregateRoot
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = default!;
    public string Key { get; private set; } = default!;
    public string Description { get; private set; } = default!;
    public Guid OwnerUserId { get; private set; }
    public DateTime CreatedUtc { get; private set; }
    public DateTime? UpdatedUtc { get; private set; }

    private ProjectRepository() { } // EF

    public static ProjectRepository Create(string name, string key, string description, Guid ownerUserId)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Name is required.");
        if (name.Length > 200)
            throw new DomainException("Name must be 200 characters or fewer.");
        if (string.IsNullOrWhiteSpace(key))
            throw new DomainException("Key is required.");
        if (key.Length > 50)
            throw new DomainException("Key must be 50 characters or fewer.");

        var repo = new ProjectRepository
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Key = key.Trim().ToLowerInvariant(),
            Description = description?.Trim() ?? string.Empty,
            OwnerUserId = ownerUserId,
            CreatedUtc = DateTime.UtcNow
        };

        repo.Raise(new RepositoryCreated(repo.Id, repo.Name, repo.OwnerUserId));
        return repo;
    }

    public void UpdateDetails(string name, string description)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Name is required.");
        if (name.Length > 200)
            throw new DomainException("Name must be 200 characters or fewer.");

        Name = name.Trim();
        Description = description?.Trim() ?? string.Empty;
        UpdatedUtc = DateTime.UtcNow;
    }

    public void EnsureOwnedBy(Guid userId, IReadOnlyCollection<string> roles)
    {
        if (OwnerUserId == userId) return;
        if (roles.Contains("Admin")) return;

        throw new UnauthorizedAccessException("You do not have access to this repository.");
    }
}
