namespace Noguchi.Infrastructure.Catalog.Models;

public sealed class PizzaCatalogItem
{
    public string? Id { get; set; }

    public string? Name { get; set; }

    public string? Category { get; set; }

    public List<string>? Ingredients { get; set; }
}