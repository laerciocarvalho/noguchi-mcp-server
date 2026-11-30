using Noguchi.Domain.Enums;

namespace Noguchi.Domain.ValueObjects;

public sealed record PizzaPrice
{
    public PizzaCategory Category { get; }
    public PizzaSize Size { get; }
    public decimal Amount { get; }

    public PizzaPrice(PizzaCategory category, PizzaSize size, decimal amount)
    {
        if (!Enum.IsDefined(category))
            throw new ArgumentOutOfRangeException(nameof(category));

        if (!Enum.IsDefined(size))
            throw new ArgumentOutOfRangeException(nameof(size));

        if (amount < 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "O preço não pode ser negativo.");

        Category = category;
        Size = size;
        Amount = amount;
    }
}
