using Catalog.Domain.Common;

namespace Catalog.Domain.Scrum;

public sealed class BoardColumn : IEquatable<BoardColumn>
{
    public string Key { get; private set; } = default!;
    public string Name { get; private set; } = default!;
    public int Order { get; private set; }
    public int? WipLimit { get; private set; }

    private BoardColumn() { } // EF

    public BoardColumn(string key, string name, int order, int? wipLimit = null)
    {
        if (string.IsNullOrWhiteSpace(key))
            throw new DomainException("Column key is required.");
        if (key.Length > 50)
            throw new DomainException("Column key must be 50 characters or fewer.");
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Column name is required.");
        if (name.Length > 100)
            throw new DomainException("Column name must be 100 characters or fewer.");
        if (wipLimit is < 0)
            throw new DomainException("WIP limit cannot be negative.");

        Key = key.Trim();
        Name = name.Trim();
        Order = order;
        WipLimit = wipLimit;
    }

    public bool Equals(BoardColumn? other) =>
        other is not null && string.Equals(Key, other.Key, StringComparison.OrdinalIgnoreCase);

    public override bool Equals(object? obj) => Equals(obj as BoardColumn);
    public override int GetHashCode() => Key.ToLowerInvariant().GetHashCode();

    public static bool operator ==(BoardColumn? a, BoardColumn? b) => a is null ? b is null : a.Equals(b);
    public static bool operator !=(BoardColumn? a, BoardColumn? b) => !(a == b);
}
