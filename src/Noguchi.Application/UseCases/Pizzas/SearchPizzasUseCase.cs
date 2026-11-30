using Noguchi.Application.Abstractions;
using Noguchi.Domain.Entities;
using Noguchi.Domain.ValueObjects;

namespace Noguchi.Application.UseCases.Pizzas;

public sealed class SearchPizzasUseCase
{
    private readonly IPizzaCatalogRepository _repository;

    public SearchPizzasUseCase(IPizzaCatalogRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyCollection<Pizza>> ExecuteAsync(
        SearchPizzasQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        ArgumentNullException.ThrowIfNull(query.Ingredients);

        if (query.Ingredients.Count == 0)
            throw new ArgumentException("Informe pelo menos um ingrediente.", nameof(query));

        if (query.Ingredients.Any(string.IsNullOrWhiteSpace))
            throw new ArgumentException("Os ingredientes não podem estar vazios.", nameof(query));

        var requestedIngredients = query.Ingredients
            .Select(name => new Ingredient(name))
            .Distinct()
            .ToHashSet();

        var pizzas = await _repository.GetAllAsync(cancellationToken);

        var results = pizzas.Where(pizza =>
        {
            var pizzaIngredients = pizza.Ingredients.ToHashSet();

            return query.MatchAllIngredients
                ? requestedIngredients.All(pizzaIngredients.Contains)
                : requestedIngredients.Any(pizzaIngredients.Contains);
        }).ToList();

        return results;
    }
}