namespace Catalog.Domain.Common.ValueObjects;

public sealed class Money : IEquatable<Money>
{
    public decimal Amount { get; private set; }
    public string Currency { get; private set; } = default!;

    private Money() { } // EF

    public Money(decimal amount, string currency)
    {
        if (string.IsNullOrWhiteSpace(currency) || currency.Length != 3)
            throw new DomainException("Currency must be a 3-letter ISO code.");
        if (amount < 0)
            throw new DomainException("Amount cannot be negative.");

        Amount = amount;
        Currency = currency.ToUpperInvariant();
    }

    public static Money Eur(decimal amount) => new(amount, "EUR");
    public static Money Usd(decimal amount) => new(amount, "USD");
    public static Money Dkk(decimal amount) => new(amount, "DKK");
    public static Money Zero(string currency) => new(0m, currency);

    public override string ToString() => $"{Amount:N2} {Currency}";

    public bool Equals(Money? other) =>
        other is not null && Amount == other.Amount && Currency == other.Currency;

    public override bool Equals(object? obj) => Equals(obj as Money);
    public override int GetHashCode() => HashCode.Combine(Amount, Currency);

    public static bool operator ==(Money? a, Money? b) => a is null ? b is null : a.Equals(b);
    public static bool operator !=(Money? a, Money? b) => !(a == b);
}
