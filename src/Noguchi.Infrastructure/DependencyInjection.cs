using Microsoft.Extensions.DependencyInjection;
using Noguchi.Application.Abstractions;
using Noguchi.Infrastructure.Catalog.Repositories;

namespace Noguchi.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string catalogFilePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(catalogFilePath);

        services.AddSingleton<IPizzaCatalogRepository>(_ => new JsonPizzaCatalogRepository(catalogFilePath));

        return services;
    }
}