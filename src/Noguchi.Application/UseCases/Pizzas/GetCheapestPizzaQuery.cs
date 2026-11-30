using Noguchi.Domain.Enums;

namespace Noguchi.Application.UseCases.Pizzas;

public sealed record GetCheapestPizzaQuery(IReadOnlyCollection<string>? Ingredients = null, PizzaCategory? Category = null, PizzaSize? Size = null);
