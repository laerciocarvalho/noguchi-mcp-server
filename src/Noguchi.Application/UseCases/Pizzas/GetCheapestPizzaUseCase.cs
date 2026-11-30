using Noguchi.Application.Abstractions;
using Noguchi.Domain.ValueObjects;

namespace Noguchi.Application.UseCases.Pizzas;

public sealed class GetCheapestPizzaUseCase
{
    private readonly IPizzaCatalogRepository _repository;

    public GetCheapestPizzaUseCase(IPizzaCatalogRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyCollection<CheapestPizzaResult>> ExecuteAsync(GetCheapestPizzaQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        if (query.Ingredients?.Any(string.IsNullOrWhiteSpace) == true)
        {
            throw new ArgumentException("Os ingredientes não podem estar vazios.", nameof(query));
        }

        var requestedIngredients = (query.Ingredients ?? Array.Empty<string>())
            .Select(name => new Ingredient(name))
            .Distinct()
            .ToHashSet();

        var pizzas = await _repository.GetAllAsync(cancellationToken);
        var pricing = await _repository.GetPricingAsync(cancellationToken);

        var eligiblePizzas = pizzas.Where(pizza =>
        {
            var matchesCategory =
                query.Category is null ||
                pizza.Category == query.Category;

            var matchesIngredients =
                requestedIngredients.Count == 0 ||
                requestedIngredients.All(pizza.Ingredients.Contains);

            return matchesCategory && matchesIngredients;
        }).ToList();

        if (eligiblePizzas.Count == 0)
            return Array.Empty<CheapestPizzaResult>();

        var eligibleOffers = eligiblePizzas
            .SelectMany(pizza =>
                Enum.GetValues<Noguchi.Domain.Enums.PizzaSize>()
                    .Where(size => query.Size is null || size == query.Size)
                    .Select(size => new CheapestPizzaResult(
                        pizza.Id,
                        pizza.Name,
                        pizza.Category,
                        size,
                        pricing.GetPrice(pizza.Category, size),
                        pizza.Ingredients
                            .Select(ingredient => ingredient.Name)
                            .ToArray())))
            .ToList();

        var lowestPrice = eligibleOffers.Min(offer => offer.Price);

        return eligibleOffers
            .Where(offer => offer.Price == lowestPrice)
            .ToList();
    }
}