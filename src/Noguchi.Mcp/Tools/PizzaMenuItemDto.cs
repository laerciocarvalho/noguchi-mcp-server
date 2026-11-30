namespace Noguchi.Mcp.Tools;

public sealed record PizzaMenuItemDto(string Id, string Name, string Category, string[] Ingredients, PizzaMenuPriceDto[] Prices);