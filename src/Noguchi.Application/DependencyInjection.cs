using Microsoft.Extensions.DependencyInjection;
using Noguchi.Application.UseCases.Pizzas;

namespace Noguchi.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<GetMenuUseCase>();
        services.AddScoped<SearchPizzasUseCase>();
        services.AddScoped<GetPizzaDetailsUseCase>();
        services.AddScoped<GetCheapestPizzaUseCase>();
        services.AddScoped<GetMenuCategoriesUseCase>();

        return services;
    }
}