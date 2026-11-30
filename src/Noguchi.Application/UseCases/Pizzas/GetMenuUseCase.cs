using Noguchi.Application.Abstractions;
using Noguchi.Domain.Entities;

namespace Noguchi.Application.UseCases.Pizzas;

public sealed class GetMenuUseCase
{
    private readonly IPizzaCatalogRepository _repository;

    public GetMenuUseCase(IPizzaCatalogRepository repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyCollection<Pizza>> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}
