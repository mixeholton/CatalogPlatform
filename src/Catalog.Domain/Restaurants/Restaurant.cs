using Catalog.Domain.Common;

namespace Catalog.Domain.Restaurants;

public sealed class Restaurant : AggregateRoot
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = default!;
    public string Cuisine { get; private set; } = default!;
    public string City { get; private set; } = default!;
    public string? Address { get; private set; }
    public int PriceLevel { get; private set; } // 1..4 ($, $$, $$$, $$$$)
    public DateTime CreatedUtc { get; private set; }

    private Restaurant() { }

    public static Restaurant Create(string name, string cuisine, string city, int priceLevel, string? address = null)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new DomainException("Name is required.");
        if (string.IsNullOrWhiteSpace(cuisine)) throw new DomainException("Cuisine is required.");
        if (string.IsNullOrWhiteSpace(city)) throw new DomainException("City is required.");
        if (priceLevel < 1 || priceLevel > 4) throw new DomainException("Price level must be 1-4.");

        return new Restaurant
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Cuisine = cuisine.Trim(),
            City = city.Trim(),
            Address = address?.Trim(),
            PriceLevel = priceLevel,
            CreatedUtc = DateTime.UtcNow
        };
    }
}
