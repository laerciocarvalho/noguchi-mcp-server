using System.ComponentModel;
using ModelContextProtocol.Server;
using Noguchi.Application.UseCases.Pizzas;
using Noguchi.Domain.Enums;

namespace Noguchi.Mcp.Tools;

[McpServerToolType]
public sealed class GetCheapestPizzaTool
{
    private readonly GetCheapestPizzaUseCase _getCheapestPizzaUseCase;

    public GetCheapestPizzaTool(GetCheapestPizzaUseCase getCheapestPizzaUseCase)
    {
        _getCheapestPizzaUseCase = getCheapestPizzaUseCase;
    }

    [McpServerTool(Name = "get_cheapest_pizza", ReadOnly = true, Idempotent = true, OpenWorld = false, UseStructuredContent = true)]
    [Description("Retorna a pizza ou as pizzas com o menor preço. Permite filtrar opcionalmente por ingredientes, categoria e tamanho.")]
    public async Task<CheapestPizzaResultDto[]> ExecuteAsync(
        CancellationToken cancellationToken,
        string[] ingredients = null!,
        PizzaCategory category = default,
        PizzaSize size = default)
    {
        var categoryFilter = category == default
            ? (PizzaCategory?)null
            : category;

        var sizeFilter = size == default
            ? (PizzaSize?)null
            : size;

        var query = new GetCheapestPizzaQuery(
            ingredients ?? [],
            categoryFilter,
            sizeFilter);

        var results = await _getCheapestPizzaUseCase.ExecuteAsync(
            query,
            cancellationToken);

        return results
            .Select(result => new CheapestPizzaResultDto(
                result.Id,
                result.Name,
                result.Category.ToString(),
                result.Size.ToString(),
                result.Price,
                result.Ingredients.ToArray()))
            .ToArray();
    }
}