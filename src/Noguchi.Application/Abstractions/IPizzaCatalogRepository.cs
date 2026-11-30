using Noguchi.Domain.Entities;

namespace Noguchi.Application.Abstractions;

public interface IPizzaCatalogRepository
{
    Task<IReadOnlyCollection<Pizza>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Pizza?> GetByIdAsync(string id, CancellationToken cancellationToken = default);

    Task<PizzaPricing> GetPricingAsync(CancellationToken cancellationToken = default);
}
