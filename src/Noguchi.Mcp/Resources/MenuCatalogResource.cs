using ModelContextProtocol.Server;
using Noguchi.Application.Abstractions;
using Noguchi.Application.UseCases.Pizzas;
using Noguchi.Mcp.Tools;
using System.ComponentModel;
using System.Text.Json;

namespace Noguchi.Mcp.Resources;

[McpServerResourceType]
public sealed class MenuCatalogResource
{
    private readonly GetMenuUseCase _getMenuUseCase;
    private readonly IPizzaCatalogRepository _repository;

    public MenuCatalogResource(GetMenuUseCase getMenuUseCase, IPizzaCatalogRepository repository)
    {
        _getMenuUseCase = getMenuUseCase;
        _repository = repository;
    }

    [McpServerResource(UriTemplate = "menu://catalog", Name = "Noguchi Menu Catalog", MimeType = "application/json")]
    [Description("Disponibiliza o cardápio completo da Pizzaria Noguchi em formato JSON, incluindo preços por tamanho e ingredientes.")]
    public async Task<string> ReadAsync(CancellationToken cancellationToken)
    {
        var pizzas = await _getMenuUseCase.ExecuteAsync(cancellationToken);

        var pricing = await _repository.GetPricingAsync(cancellationToken);

        var result = pizzas
            .Select(pizza => PizzaMenuItemMapper.Map(pizza, pricing))
            .ToArray();

        return JsonSerializer.Serialize(result,
            new JsonSerializerOptions
            {
                WriteIndented = true
            });
    }
}