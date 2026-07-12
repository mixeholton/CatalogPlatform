using Catalog.Domain.Common;
using Catalog.Domain.Scrum.Events;

namespace Catalog.Domain.Scrum;

public sealed class Board : AggregateRoot
{
    private readonly List<BoardColumn> _columns = new();

    public Guid Id { get; private set; }
    public Guid RepositoryId { get; private set; }
    public string Name { get; private set; } = default!;
    public string Description { get; private set; } = default!;
    public IReadOnlyList<BoardColumn> Columns => _columns.AsReadOnly();
    public DateTime CreatedUtc { get; private set; }

    private Board() { } // EF

    public static Board Create(Guid repositoryId, string name, string description, IReadOnlyList<BoardColumn> columns)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Name is required.");
        if (name.Length > 200)
            throw new DomainException("Name must be 200 characters or fewer.");

        ValidateColumns(columns);

        var board = new Board
        {
            Id = Guid.NewGuid(),
            RepositoryId = repositoryId,
            Name = name.Trim(),
            Description = description?.Trim() ?? string.Empty,
            CreatedUtc = DateTime.UtcNow
        };
        board._columns.AddRange(columns);

        board.Raise(new BoardCreated(board.Id, board.RepositoryId, board.Name));
        return board;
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

    public void ReplaceColumns(IReadOnlyList<BoardColumn> columns)
    {
        ValidateColumns(columns);

        _columns.Clear();
        _columns.AddRange(columns);
    }

    public bool HasColumn(string key) =>
        _columns.Any(c => string.Equals(c.Key, key, StringComparison.OrdinalIgnoreCase));

    private static void ValidateColumns(IReadOnlyList<BoardColumn> columns)
    {
        if (columns is null || columns.Count == 0)
            throw new DomainException("A board must have at least one column.");

        var duplicateKey = columns
            .GroupBy(c => c.Key, StringComparer.OrdinalIgnoreCase)
            .FirstOrDefault(g => g.Count() > 1);

        if (duplicateKey is not null)
            throw new DomainException($"Duplicate column key '{duplicateKey.Key}'.");
    }
}
