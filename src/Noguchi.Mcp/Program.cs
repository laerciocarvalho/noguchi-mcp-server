using ModelContextProtocol.AspNetCore;
using Noguchi.Application;
using Noguchi.Infrastructure;
using Noguchi.Mcp.Prompts;
using Noguchi.Mcp.Resources;
using Noguchi.Mcp.Tools;

var builder = WebApplication.CreateBuilder(args);

var catalogFilePath = Path.Combine(AppContext.BaseDirectory, "Catalog", "Data", "menu.json");

builder.Services.AddApplication();
builder.Services.AddInfrastructure(catalogFilePath);

builder.Services
    .AddMcpServer()
    .WithHttpTransport(options =>
    {
        options.SessionMode = HttpServerSessionMode.Stateless;
    })
    .WithTools<GetMenuTool>()
    .WithTools<GetPizzaDetailsTool>()
    .WithTools<SearchPizzasTool>()
    .WithTools<GetCheapestPizzaTool>()
    .WithTools<GetMenuCategoriesTool>()
    .WithResources<MenuCatalogResource>()
    .WithResources<MenuIngredientsResource>()
    .WithPrompts<PizzaRecommendationPrompt>();

var app = builder.Build();

app.UseHttpsRedirection();

app.MapMcp();

app.Run();