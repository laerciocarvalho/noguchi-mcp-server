namespace Noguchi.Application.UseCases.Pizzas;

public sealed record SearchPizzasQuery(IReadOnlyCollection<string> Ingredients, bool MatchAllIngredients = false);
