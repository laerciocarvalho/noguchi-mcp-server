namespace Noguchi.Infrastructure.Catalog.Models;

public sealed class PizzaCatalogDocument
{
    public List<PizzaCatalogItem>? Pizzas { get; set; }

    public List<PizzaPriceCatalogItem>? Pricing { get; set; }
}