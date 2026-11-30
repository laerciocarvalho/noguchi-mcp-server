using System.ComponentModel;
using ModelContextProtocol.Server;
using Noguchi.Application.Abstractions;
using Noguchi.Application.UseCases.Pizzas;

namespace Noguchi.Mcp.Tools;

[McpServerToolType]
public sealed class GetPizzaDetailsTool
{
    private readonly GetPizzaDetailsUseCase _getPizzaDetailsUseCase;
    private readonly IPizzaCatalogRepository _repository;

    public GetPizzaDetailsTool(GetPizzaDetailsUseCase getPizzaDetailsUseCase, IPizzaCatalogRepository repository)
    {
        _getPizzaDetailsUseCase = getPizzaDetailsUseCase;
        _repository = repository;
    }

    [McpServerTool(Name = "get_pizza_details", ReadOnly = true, Idempotent = true, OpenWorld = false, UseStructuredContent = true)]
    [Description("Retorna os detalhes de uma pizza específica, incluindo nome, categoria, preços por tamanho e ingredientes. Informe o ID da pizza.")]
    public async Task<PizzaMenuItemDto?> ExecuteAsync(string id, CancellationToken cancellationToken)
    {
        var pizza = await _getPizzaDetailsUseCase.ExecuteAsync(id, cancellationToken);

        if (pizza is null)
            return null;

        var pricing = await _repository.GetPricingAsync(cancellationToken);

        return PizzaMenuItemMapper.Map(pizza, pricing);
    }
}