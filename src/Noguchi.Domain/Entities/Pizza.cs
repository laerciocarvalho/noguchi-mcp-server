using Noguchi.Domain.Enums;
using Noguchi.Domain.ValueObjects;

namespace Noguchi.Domain.Entities;

public sealed class Pizza
{
    private readonly List<Ingredient> _ingredients;

    public string Id { get; }
    public string Name { get; }
    public PizzaCategory Category { get; }
    public IReadOnlyCollection<Ingredient> Ingredients => _ingredients.AsReadOnly();

    public Pizza(string id, string name, PizzaCategory category, IEnumerable<Ingredient> ingredients)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(ingredients);

        if (!Enum.IsDefined(category))
            throw new ArgumentOutOfRangeException(nameof(category));

        var ingredientList = ingredients.Distinct().ToList();

        if (ingredientList.Count == 0)
            throw new ArgumentException("A pizza deve possuir pelo menos um ingrediente.", nameof(ingredients));

        Id = id.Trim();
        Name = name.Trim();
        Category = category;
        _ingredients = ingredientList;
    }
}