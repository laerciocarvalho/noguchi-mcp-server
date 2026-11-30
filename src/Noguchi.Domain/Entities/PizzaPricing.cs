using Noguchi.Domain.Enums;
using Noguchi.Domain.ValueObjects;

namespace Noguchi.Domain.Entities;

public sealed class PizzaPricing
{
    private readonly List<PizzaPrice> _prices;

    public IReadOnlyCollection<PizzaPrice> Prices => _prices.AsReadOnly();


    public PizzaPricing(IEnumerable<PizzaPrice> prices)
    {
        ArgumentNullException.ThrowIfNull(prices);

        var priceList = prices.ToList();

        if (priceList.Count == 0)
            throw new ArgumentException("A tabela de preços não pode estar vazia.", nameof(prices));

        var duplicatedCombinations = priceList
            .GroupBy(price => new { price.Category, price.Size })
            .Any(group => group.Count() > 1);

        if (duplicatedCombinations)
            throw new ArgumentException("Não pode existir mais de um preço para a mesma categoria e tamanho.", nameof(prices));

        var expectedCombinations =
            from category in Enum.GetValues<PizzaCategory>()
            from size in Enum.GetValues<PizzaSize>()
            select (Category: category, Size: size);

        var actualCombinations = priceList.Select(price => (price.Category, price.Size)).ToHashSet();

        var missingCombinations = expectedCombinations.Except(actualCombinations).ToList();

        if (missingCombinations.Count > 0)
            throw new ArgumentException($"A tabela de preços está incompleta. Faltam {missingCombinations.Count} combinações.", nameof(prices));

        _prices = priceList;
    }


    public decimal GetPrice(PizzaCategory category, PizzaSize size)
    {
        var price = _prices.FirstOrDefault(item => item.Category == category && item.Size == size);

        return price?.Amount ?? throw new InvalidOperationException($"Preço não encontrado para a categoria '{category}' e tamanho '{size}'.");
    }
}
