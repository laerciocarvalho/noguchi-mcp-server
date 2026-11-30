using System.ComponentModel;
using ModelContextProtocol.Server;
using Noguchi.Application.UseCases.Pizzas;

namespace Noguchi.Mcp.Tools;

[McpServerToolType]
public sealed class GetMenuCategoriesTool
{
    private readonly GetMenuCategoriesUseCase _getMenuCategoriesUseCase;

    public GetMenuCategoriesTool(GetMenuCategoriesUseCase getMenuCategoriesUseCase)
    {
        _getMenuCategoriesUseCase = getMenuCategoriesUseCase;
    }

    [McpServerTool(Name = "get_menu_categories", ReadOnly = true, Idempotent = true, OpenWorld = false, UseStructuredContent = true)]
    [Description("Retorna as categorias de pizzas disponíveis no cardápio da Pizzaria Noguchi.")]
    public async Task<string[]> ExecuteAsync(CancellationToken cancellationToken)
    {
        var categories = await _getMenuCategoriesUseCase.ExecuteAsync(cancellationToken);

        return categories
            .Select(category => category.ToString())
            .ToArray();
    }
}