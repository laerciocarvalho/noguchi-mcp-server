using Noguchi.Application.Abstractions;
using Noguchi.Domain.Enums;

namespace Noguchi.Application.UseCases.Pizzas;

public sealed class GetMenuCategoriesUseCase
{
    private readonly IPizzaCatalogRepository _repository;

    public GetMenuCategoriesUseCase(IPizzaCatalogRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyCollection<PizzaCategory>> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        var pizzas = await _repository.GetAllAsync(cancellationToken);

        return pizzas
            .Select(pizza => pizza.Category)
            .Distinct()
            .OrderBy(category => category)
            .ToList();
    }
}