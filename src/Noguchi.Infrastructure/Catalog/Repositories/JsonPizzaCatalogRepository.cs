using System.Text.Json;
using Noguchi.Application.Abstractions;
using Noguchi.Domain.Entities;
using Noguchi.Domain.Enums;
using Noguchi.Domain.ValueObjects;
using Noguchi.Infrastructure.Catalog.Models;

namespace Noguchi.Infrastructure.Catalog.Repositories;

public sealed class JsonPizzaCatalogRepository : IPizzaCatalogRepository
{
    private readonly string _catalogFilePath;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public JsonPizzaCatalogRepository(string catalogFilePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(catalogFilePath);

        _catalogFilePath = catalogFilePath;
    }

    public async Task<IReadOnlyCollection<Pizza>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var document = await LoadCatalogAsync(cancellationToken);

        return document.Pizzas!.Select(MapToDomain).ToList();
    }

    public async Task<Pizza?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);

        var pizzas = await GetAllAsync(cancellationToken);

        return pizzas.FirstOrDefault(pizza => string.Equals(pizza.Id, id.Trim(), StringComparison.OrdinalIgnoreCase));
    }

    public async Task<PizzaPricing> GetPricingAsync(CancellationToken cancellationToken = default)
    {
        var document = await LoadCatalogAsync(cancellationToken);

        var prices = document.Pricing!.Select(MapPriceToDomain);

        return new PizzaPricing(prices);
    }

    private async Task<PizzaCatalogDocument> LoadCatalogAsync(CancellationToken cancellationToken)
    {
        await using var stream = File.OpenRead(_catalogFilePath);

        var document = await JsonSerializer.DeserializeAsync<PizzaCatalogDocument>(stream, JsonOptions, cancellationToken);

        if (document is null)
        {
            throw new InvalidDataException("O arquivo do catálogo contém um JSON nulo ou inválido.");
        }

        if (document.Pizzas is null)
        {
            throw new InvalidDataException("O catálogo não possui uma coleção de pizzas válida.");
        }

        if (document.Pricing is null)
        {
            throw new InvalidDataException("O catálogo não possui uma tabela de preços válida.");
        }

        return document;
    }

    private static Pizza MapToDomain(PizzaCatalogItem item)
    {
        if (item is null)
            throw new InvalidDataException("O catálogo contém um item de pizza nulo.");

        if (string.IsNullOrWhiteSpace(item.Id))
            throw new InvalidDataException("Uma pizza do catálogo não possui identificador.");

        if (string.IsNullOrWhiteSpace(item.Name))
            throw new InvalidDataException($"A pizza '{item.Id}' não possui nome.");

        if (string.IsNullOrWhiteSpace(item.Category))
            throw new InvalidDataException($"A pizza '{item.Name}' não possui categoria.");

        if (item.Ingredients is null)
            throw new InvalidDataException($"A pizza '{item.Name}' não possui uma lista de ingredientes válida.");

        if (!Enum.TryParse<PizzaCategory>(item.Category, ignoreCase: false, out var category) || !Enum.IsDefined(category))
        {
            throw new InvalidDataException($"Categoria inválida no catálogo: '{item.Category}'.");
        }

        var ingredients = item.Ingredients.Select(name => new Ingredient(name));

        return new Pizza(item.Id, item.Name, category, ingredients);
    }

    private static PizzaPrice MapPriceToDomain(PizzaPriceCatalogItem item)
    {
        if (item is null)
            throw new InvalidDataException("A tabela de preços contém um registro nulo.");

        if (string.IsNullOrWhiteSpace(item.Category))
            throw new InvalidDataException("Um preço não possui categoria.");

        if (string.IsNullOrWhiteSpace(item.Size))
            throw new InvalidDataException("Um preço não possui tamanho.");

        if (!Enum.TryParse<PizzaCategory>(item.Category, ignoreCase: false, out var category) || !Enum.IsDefined(category))
        {
            throw new InvalidDataException($"Categoria inválida na tabela de preços: '{item.Category}'.");
        }

        if (!Enum.TryParse<PizzaSize>(item.Size, ignoreCase: false, out var size) || !Enum.IsDefined(size))
        {
            throw new InvalidDataException($"Tamanho inválido na tabela de preços: '{item.Size}'.");
        }

        try
        {
            return new PizzaPrice(category, size, item.Amount);
        }
        catch (ArgumentOutOfRangeException exception)
        {
            throw new InvalidDataException("A tabela de preços contém um valor inválido.", exception);
        }
    }
}