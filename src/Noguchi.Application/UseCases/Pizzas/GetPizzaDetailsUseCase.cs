using Noguchi.Application.Abstractions;
using Noguchi.Domain.Entities;

namespace Noguchi.Application.UseCases.Pizzas;

public sealed class GetPizzaDetailsUseCase
{
    private readonly IPizzaCatalogRepository _repository;

    public GetPizzaDetailsUseCase(IPizzaCatalogRepository repository)
    {
        _repository = repository;
    }

    public Task<Pizza?> ExecuteAsync(string id, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);

        return _repository.GetByIdAsync(id.Trim(), cancellationToken);
    }
}