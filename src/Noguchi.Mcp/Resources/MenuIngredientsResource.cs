using System.ComponentModel;
using System.Text.Json;
using ModelContextProtocol.Server;
using Noguchi.Application.UseCases.Pizzas;

namespace Noguchi.Mcp.Resources;

[McpServerResourceType]
public sealed class MenuIngredientsResource
{
    private readonly GetMenuUseCase _getMenuUseCase;

    public MenuIngredientsResource(GetMenuUseCase getMenuUseCase)
    {
        _getMenuUseCase = getMenuUseCase;
    }

    [McpServerResource(UriTemplate = "menu://ingredients", Name = "Noguchi Menu Ingredients", MimeType = "application/json")]
    [Description("Disponibiliza a lista de ingredientes distintos utilizados nas pizzas do cardápio da Pizzaria Noguchi.")]
    public async Task<string> ReadAsync(CancellationToken cancellationToken)
    {
        var pizzas = await _getMenuUseCase.ExecuteAsync(cancellationToken);

        var ingredients = pizzas
            .SelectMany(pizza => pizza.Ingredients)
            .Select(ingredient => ingredient.Name)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(name => name, StringComparer.OrdinalIgnoreCase)
            .ToArray();

        return JsonSerializer.Serialize(ingredients,
            new JsonSerializerOptions
            {
                WriteIndented = true
            });
    }
}