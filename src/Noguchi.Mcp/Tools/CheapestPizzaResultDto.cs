namespace Noguchi.Mcp.Tools;

public sealed record CheapestPizzaResultDto(
    string Id,
    string Name,
    string Category,
    string Size,
    decimal Price,
    string[] Ingredients);
