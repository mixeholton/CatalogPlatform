using Catalog.Domain.Common;
using Catalog.Domain.Scrum.Events;

namespace Catalog.Domain.Scrum;

public sealed class Sprint : AggregateRoot
{
    public Guid Id { get; private set; }
    public Guid RepositoryId { get; private set; }
    public string Name { get; private set; } = default!;
    public string Goal { get; private set; } = default!;
    public DateTime StartDateUtc { get; private set; }
    public DateTime EndDateUtc { get; private set; }
    public DateTime CreatedUtc { get; private set; }
    public DateTime? UpdatedUtc { get; private set; }

    private Sprint() { } // EF

    public static Sprint Create(Guid repositoryId, string name, string goal, DateTime startDateUtc, DateTime endDateUtc)
    {
        ValidateName(name);
        ValidateDates(startDateUtc, endDateUtc);

        var sprint = new Sprint
        {
            Id = Guid.NewGuid(),
            RepositoryId = repositoryId,
            Name = name.Trim(),
            Goal = goal?.Trim() ?? string.Empty,
            StartDateUtc = startDateUtc,
            EndDateUtc = endDateUtc,
            CreatedUtc = DateTime.UtcNow
        };

        sprint.Raise(new SprintCreated(sprint.Id, sprint.RepositoryId, sprint.Name));
        return sprint;
    }

    public void UpdateDetails(string name, string goal, DateTime startDateUtc, DateTime endDateUtc)
    {
        ValidateName(name);
        ValidateDates(startDateUtc, endDateUtc);

        Name = name.Trim();
        Goal = goal?.Trim() ?? string.Empty;
        StartDateUtc = startDateUtc;
        EndDateUtc = endDateUtc;
        UpdatedUtc = DateTime.UtcNow;

        Raise(new SprintUpdated(Id));
    }

    private static void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Name is required.");
        if (name.Length > 200)
            throw new DomainException("Name must be 200 characters or fewer.");
    }

    private static void ValidateDates(DateTime startDateUtc, DateTime endDateUtc)
    {
        if (endDateUtc <= startDateUtc)
            throw new DomainException("End date must be after start date.");
    }
}
