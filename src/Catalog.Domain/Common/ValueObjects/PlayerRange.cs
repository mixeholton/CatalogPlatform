namespace Catalog.Domain.Common.ValueObjects;

public sealed class PlayerRange : IEquatable<PlayerRange>
{
    public int Min { get; private set; }
    public int Max { get; private set; }

    private PlayerRange() { } // EF

    public PlayerRange(int min, int max)
    {
        if (min < 1) throw new DomainException("Minimum players must be at least 1.");
        if (max < min) throw new DomainException("Maximum players must be greater than or equal to minimum.");

        Min = min;
        Max = max;
    }

    public bool Includes(int playerCount) => playerCount >= Min && playerCount <= Max;

    public override string ToString() => Min == Max ? $"{Min}" : $"{Min}–{Max}";

    public bool Equals(PlayerRange? other) =>
        other is not null && Min == other.Min && Max == other.Max;

    public override bool Equals(object? obj) => Equals(obj as PlayerRange);
    public override int GetHashCode() => HashCode.Combine(Min, Max);

    public static bool operator ==(PlayerRange? a, PlayerRange? b) => a is null ? b is null : a.Equals(b);
    public static bool operator !=(PlayerRange? a, PlayerRange? b) => !(a == b);
}
