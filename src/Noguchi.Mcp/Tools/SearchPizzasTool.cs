using System.ComponentModel;
using ModelContextProtocol.Server;
using Noguchi.Application.Abstractions;
using Noguchi.Application.UseCases.Pizzas;

namespace Noguchi.Mcp.Tools;

[McpServerToolType]
public sealed class SearchPizzasTool
{
    private readonly SearchPizzasUseCase _searchPizzasUseCase;
    private readonly IPizzaCatalogRepository _repository;

    public SearchPizzasTool(SearchPizzasUseCase searchPizzasUseCase, IPizzaCatalogRepository repository)
    {
        _searchPizzasUseCase = searchPizzasUseCase;
        _repository = repository;
    }

    [McpServerTool(Name = "search_pizzas", ReadOnly = true, Idempotent = true, OpenWorld = false, UseStructuredContent = true)]
    [Description("Pesquisa pizzas por ingredientes. Informe um ou mais ingredientes e escolha se todos devem estar presentes ou se basta encontrar qualquer um deles. Retorna também os preços por tamanho.")]
    public async Task<PizzaMenuItemDto[]> ExecuteAsync(string[] ingredients, bool matchAllIngredients, CancellationToken cancellationToken)
    {
        var query = new SearchPizzasQuery(ingredients, matchAllIngredients);

        var pizzas = await _searchPizzasUseCase.ExecuteAsync(query, cancellationToken);

        var pricing = await _repository.GetPricingAsync(cancellationToken);

        return pizzas.Select(pizza => PizzaMenuItemMapper.Map(pizza, pricing)).ToArray();
    }
}