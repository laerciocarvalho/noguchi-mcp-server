using Noguchi.Domain.Enums;

namespace Noguchi.Application.UseCases.Pizzas;

public sealed record CheapestPizzaResult(string Id, string Name, PizzaCategory Category, PizzaSize Size, decimal Price, IReadOnlyCollection<string> Ingredients);