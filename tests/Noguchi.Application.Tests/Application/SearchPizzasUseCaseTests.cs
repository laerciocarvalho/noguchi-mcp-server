using Noguchi.Application.Abstractions;
using Noguchi.Application.UseCases.Pizzas;
using Noguchi.Domain.Entities;
using Noguchi.Domain.Enums;
using Noguchi.Domain.ValueObjects;

namespace Noguchi.Application.Tests;

public class SearchPizzasUseCaseTests
{
    private readonly SearchPizzasUseCase _useCase;

    public SearchPizzasUseCaseTests()
    {
        var pizzas = new List<Pizza>
        {
            new(
                "pizza-01",
                "Marguerita",
                PizzaCategory.Traditional,
                new[]
                {
                    new Ingredient("Mussarela"),
                    new Ingredient("Tomate"),
                    new Ingredient("Manjericão")
                }),

            new(
                "pizza-02",
                "Calabresa",
                PizzaCategory.Traditional,
                new[]
                {
                    new Ingredient("Calabresa"),
                    new Ingredient("Cebola"),
                    new Ingredient("Orégano")
                }),

            new(
                "pizza-03",
                "Portuguesa",
                PizzaCategory.Special,
                new[]
                {
                    new Ingredient("Presunto"),
                    new Ingredient("Cebola"),
                    new Ingredient("Tomate"),
                    new Ingredient("Ovo")
                })
        };

        var repository = new FakePizzaCatalogRepository(pizzas);

        _useCase = new SearchPizzasUseCase(repository);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldFindPizzasByIngredient()
    {
        // Arrange
        var query = new SearchPizzasQuery(new[] { "cebola" });

        // Act
        var result = await _useCase.ExecuteAsync(query);

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Contains(result, pizza => pizza.Name == "Calabresa");
        Assert.Contains(result, pizza => pizza.Name == "Portuguesa");
    }

    [Fact]
    public async Task ExecuteAsync_ShouldMatchAllIngredients()
    {
        // Arrange
        var query = new SearchPizzasQuery(new[] { "cebola", "tomate" }, MatchAllIngredients: true);

        // Act
        var result = await _useCase.ExecuteAsync(query);

        // Assert
        var pizza = Assert.Single(result);
        Assert.Equal("Portuguesa", pizza.Name);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldMatchAnyIngredient()
    {
        // Arrange
        var query = new SearchPizzasQuery(new[] { "cebola", "tomate" }, MatchAllIngredients: false);

        // Act
        var result = await _useCase.ExecuteAsync(query);

        // Assert
        Assert.Equal(3, result.Count);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldThrowWhenIngredientsAreEmpty()
    {
        // Arrange
        var query = new SearchPizzasQuery(Array.Empty<string>());

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _useCase.ExecuteAsync(query));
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
            var pizza = _pizzas.FirstOrDefault(pizza => pizza.Id == id);

            return Task.FromResult(pizza);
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