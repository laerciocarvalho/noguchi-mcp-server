using Noguchi.Application.Abstractions;
using Noguchi.Application.UseCases.Pizzas;
using Noguchi.Domain.Entities;
using Noguchi.Domain.Enums;
using Noguchi.Domain.ValueObjects;

namespace Noguchi.Application.Tests.Application;

public class GetMenuCategoriesUseCaseTests
{
    [Fact]
    public async Task ExecuteAsync_ShouldReturnDistinctCategories()
    {
        // Arrange
        var pizzas = new List<Pizza>
        {
            CreatePizza("pizza-01", "Marguerita", PizzaCategory.Traditional),
            CreatePizza("pizza-02", "Calabresa", PizzaCategory.Traditional),
            CreatePizza("pizza-03", "Portuguesa", PizzaCategory.Special)
        };

        var repository = new FakePizzaCatalogRepository(pizzas);
        var useCase = new GetMenuCategoriesUseCase(repository);

        // Act
        var result = await useCase.ExecuteAsync();

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Contains(PizzaCategory.Traditional, result);
        Assert.Contains(PizzaCategory.Special, result);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldReturnEmptyWhenCatalogIsEmpty()
    {
        // Arrange
        var repository = new FakePizzaCatalogRepository(Array.Empty<Pizza>());

        var useCase = new GetMenuCategoriesUseCase(repository);

        // Act
        var result = await useCase.ExecuteAsync();

        // Assert
        Assert.Empty(result);
    }

    private static Pizza CreatePizza(string id, string name, PizzaCategory category)
    {
        return new Pizza(id, name, category, new[] { new Ingredient("Mussarela") });
    }

    private sealed class FakePizzaCatalogRepository : IPizzaCatalogRepository
    {
        private readonly IReadOnlyCollection<Pizza> _pizzas;

        public FakePizzaCatalogRepository(IReadOnlyCollection<Pizza> pizzas)
        {
            _pizzas = pizzas;
        }

        public Task<IReadOnlyCollection<Pizza>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return Task.FromResult(_pizzas);
        }

        public Task<Pizza?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(_pizzas.FirstOrDefault(pizza => pizza.Id == id));
        }
        public Task<PizzaPricing> GetPricingAsync(CancellationToken cancellationToken = default)
        {
            var prices = new List<PizzaPrice>();

            foreach (var category in Enum.GetValues<PizzaCategory>())
            {
                foreach (var size in Enum.GetValues<PizzaSize>())
                {
                    prices.Add(new PizzaPrice(category, size, 40.00m));
                }
            }

            return Task.FromResult(new PizzaPricing(prices));
        }
    }
}