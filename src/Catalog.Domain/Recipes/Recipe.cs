using Catalog.Domain.Common;

namespace Catalog.Domain.Recipes;

public sealed class Recipe : AggregateRoot
{
    public Guid Id { get; private set; }
    public string Title { get; private set; } = default!;
    public string Instructions { get; private set; } = default!;
    public int Servings { get; private set; }
    public TimeSpan PrepTime { get; private set; }
    public TimeSpan CookTime { get; private set; }
    public string? Cuisine { get; private set; }
    public DateTime CreatedUtc { get; private set; }

    private Recipe() { }

    public static Recipe Create(string title, string instructions, int servings, TimeSpan prepTime, TimeSpan cookTime, string? cuisine = null)
    {
        if (string.IsNullOrWhiteSpace(title)) throw new DomainException("Title is required.");
        if (string.IsNullOrWhiteSpace(instructions)) throw new DomainException("Instructions are required.");
        if (servings < 1) throw new DomainException("Servings must be at least 1.");

        return new Recipe
        {
            Id = Guid.NewGuid(),
            Title = title.Trim(),
            Instructions = instructions.Trim(),
            Servings = servings,
            PrepTime = prepTime,
            CookTime = cookTime,
            Cuisine = cuisine?.Trim(),
            CreatedUtc = DateTime.UtcNow
        };
    }
}
