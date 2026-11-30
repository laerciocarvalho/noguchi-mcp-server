using System.ComponentModel;
using ModelContextProtocol.Server;
using Noguchi.Application.Abstractions;
using Noguchi.Application.UseCases.Pizzas;

namespace Noguchi.Mcp.Tools;

[McpServerToolType]
public sealed class GetMenuTool
{
    private readonly GetMenuUseCase _getMenuUseCase;
    private readonly IPizzaCatalogRepository _repository;

    public GetMenuTool(GetMenuUseCase getMenuUseCase, IPizzaCatalogRepository repository)
    {
        _getMenuUseCase = getMenuUseCase;
        _repository = repository;
    }

    [McpServerTool(Name = "get_menu", ReadOnly = true, Idempotent = true, OpenWorld = false, UseStructuredContent = true)]
    [Description("Retorna o cardápio completo da Pizzaria Noguchi, incluindo nomes, categorias, preços por tamanho e ingredientes das pizzas.")]
    public async Task<PizzaMenuItemDto[]> ExecuteAsync(CancellationToken cancellationToken)
    {
        var pizzas = await _getMenuUseCase.ExecuteAsync(cancellationToken);

        var pricing = await _repository.GetPricingAsync(cancellationToken);

        return pizzas
            .Select(pizza => PizzaMenuItemMapper.Map(pizza, pricing))
            .ToArray();
    }
}