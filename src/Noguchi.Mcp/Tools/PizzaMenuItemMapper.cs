using Noguchi.Domain.Entities;
using Noguchi.Domain.Enums;

namespace Noguchi.Mcp.Tools;

public static class PizzaMenuItemMapper
{
    public static PizzaMenuItemDto Map(Pizza pizza, PizzaPricing pricing)
    {
        ArgumentNullException.ThrowIfNull(pizza);
        ArgumentNullException.ThrowIfNull(pricing);

        var prices = Enum.GetValues<PizzaSize>()
            .Select(size => new PizzaMenuPriceDto(
                size.ToString(),
                GetSizeLabel(size),
                pricing.GetPrice(pizza.Category, size)))
            .ToArray();

        return new PizzaMenuItemDto(
            pizza.Id,
            pizza.Name,
            pizza.Category.ToString(),
            pizza.Ingredients
                .Select(ingredient => ingredient.Name)
                .ToArray(),
            prices);
    }

    private static string GetSizeLabel(PizzaSize size)
    {
        return size switch
        {
            PizzaSize.Small => "Broto",
            PizzaSize.Large => "Grande",
            PizzaSize.Giant => "Gigante",
            _ => throw new ArgumentOutOfRangeException(nameof(size))
        };
    }
}