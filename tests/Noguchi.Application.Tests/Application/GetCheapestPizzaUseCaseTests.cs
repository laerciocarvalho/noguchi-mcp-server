using Noguchi.Application.Abstractions;
using Noguchi.Application.UseCases.Pizzas;
using Noguchi.Domain.Entities;
using Noguchi.Domain.Enums;
using Noguchi.Domain.ValueObjects;

namespace Noguchi.Application.Tests.Application;

public class GetCheapestPizzaUseCaseTests
{
    private readonly GetCheapestPizzaUseCase _useCase;

    public GetCheapestPizzaUseCaseTests()
    {
        var pizzas = new List<Pizza>
        {
            CreatePizza("pizza-01", "Marguerita", PizzaCategory.Traditional, "Mussarela", "Tomate"),
            CreatePizza("pizza-02", "Calabresa", PizzaCategory.Traditional, "Calabresa", "Cebola"),
            CreatePizza("pizza-03", "Portuguesa", PizzaCategory.Special, "Presunto", "Cebola", "Tomate"),
            CreatePizza("pizza-04", "Quatro Queijos", PizzaCategory.Special, "Mussarela", "Gorgonzola")
        };

        var repository = new FakePizzaCatalogRepository(pizzas);

        _useCase = new GetCheapestPizzaUseCase(repository);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldReturnAllCheapestPizzas()
    {
        // Act
        var result = await _useCase.ExecuteAsync(new GetCheapestPizzaQuery());

        // Assert
        Assert.Equal(2, result.Count);
        Assert.All(result, pizza =>
        {
            Assert.Equal(40.00m, pizza.Price);
            Assert.Equal(PizzaSize.Small, pizza.Size);
        });
    }

    [Fact]
    public async Task ExecuteAsync_ShouldFilterByIngredients()
    {
        // Arrange
        var query = new GetCheapestPizzaQuery(Ingredients: new[] { "cebola" });

        // Act
        var result = await _useCase.ExecuteAsync(query);

        // Assert
        var pizza = Assert.Single(result);
        Assert.Equal("Calabresa", pizza.Name);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldFilterByCategory()
    {
        // Arrange
        var query = new GetCheapestPizzaQuery(Category: PizzaCategory.Special);

        // Act
        var result = await _useCase.ExecuteAsync(query);

        // Assert
        Assert.Equal(2, result.Count);
        Assert.All(result, pizza => Assert.Equal(45.00m, pizza.Price));

        Assert.Contains(result, pizza => pizza.Name == "Portuguesa");
        Assert.Contains(result, pizza => pizza.Name == "Quatro Queijos");
    }

    [Fact]
    public async Task ExecuteAsync_ShouldReturnEmptyWhenNoPizzaMatches()
    {
        // Arrange
        var query = new GetCheapestPizzaQuery(Ingredients: new[] { "Abacaxi" });

        // Act
        var result = await _useCase.ExecuteAsync(query);

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldThrowWhenIngredientIsEmpty()
    {
        // Arrange
        var query = new GetCheapestPizzaQuery(Ingredients: new[] { " " });

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _useCase.ExecuteAsync(query));
    }

    private static Pizza CreatePizza(string id, string name, PizzaCategory category, params string[] ingredients)
    {
        return new Pizza(id, name, category, ingredients.Select(name => new Ingredient(name)));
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

        public Task<Pizza?> GetByIdAsync(
            string id,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(
                _pizzas.FirstOrDefault(pizza => pizza.Id == id));
        }
        public Task<PizzaPricing> GetPricingAsync(CancellationToken cancellationToken = default)
        {
            var prices = new List<PizzaPrice>();

            foreach (var category in Enum.GetValues<PizzaCategory>())
            {
                foreach (var size in Enum.GetValues<PizzaSize>())
                {
                    var amount = category switch
                    {
                        PizzaCategory.Traditional or
                        PizzaCategory.TraditionalDessert => size switch
                        {
                            PizzaSize.Small => 40.00m,
                            PizzaSize.Large => 60.00m,
                            PizzaSize.Giant => 85.00m,
                            _ => throw new ArgumentOutOfRangeException(nameof(size))
                        },

                        PizzaCategory.Special or
                        PizzaCategory.SpecialDessert => size switch
                        {
                            PizzaSize.Small => 45.00m,
                            PizzaSize.Large => 75.00m,
                            PizzaSize.Giant => 105.00m,
                            _ => throw new ArgumentOutOfRangeException(nameof(size))
                        },

                        PizzaCategory.Premium or
                        PizzaCategory.PremiumDessert => size switch
                        {
                            PizzaSize.Small => 55.00m,
                            PizzaSize.Large => 85.00m,
                            PizzaSize.Giant => 120.00m,
                            _ => throw new ArgumentOutOfRangeException(nameof(size))
                        },

                        _ => throw new ArgumentOutOfRangeException(nameof(category))
                    };

                    prices.Add(new PizzaPrice(category, size, amount));
                }
            }

            return Task.FromResult(new PizzaPricing(prices));
        }
    }
}
