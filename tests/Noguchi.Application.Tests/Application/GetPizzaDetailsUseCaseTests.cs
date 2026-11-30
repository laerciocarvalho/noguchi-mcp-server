using Noguchi.Application.Abstractions;
using Noguchi.Application.UseCases.Pizzas;
using Noguchi.Domain.Entities;
using Noguchi.Domain.Enums;
using Noguchi.Domain.ValueObjects;

namespace Noguchi.Application.Tests.Application;

public class GetPizzaDetailsUseCaseTests
{
    private readonly GetPizzaDetailsUseCase _useCase;

    public GetPizzaDetailsUseCaseTests()
    {
        var pizza = new Pizza(
            "pizza-marguerita",
            "Marguerita",
            PizzaCategory.Traditional,
            new[]
            {
                new Ingredient("Mussarela"),
                new Ingredient("Tomate"),
                new Ingredient("Manjericão")
            });

        var repository = new FakePizzaCatalogRepository(pizza);

        _useCase = new GetPizzaDetailsUseCase(repository);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldReturnPizzaWhenIdExists()
    {
        // Act
        var result = await _useCase.ExecuteAsync("pizza-marguerita");

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Marguerita", result.Name);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldReturnNullWhenIdDoesNotExist()
    {
        // Act
        var result = await _useCase.ExecuteAsync("pizza-inexistente");

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldThrowWhenIdIsEmpty()
    {
        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _useCase.ExecuteAsync(" "));
    }

    private sealed class FakePizzaCatalogRepository : IPizzaCatalogRepository
    {
        private readonly Pizza _pizza;

        public FakePizzaCatalogRepository(Pizza pizza)
        {
            _pizza = pizza;
        }

        public Task<Pizza?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
        {
            Pizza? result = _pizza.Id == id ? _pizza : null;

            return Task.FromResult(result);
        }

        public Task<IReadOnlyCollection<Pizza>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            IReadOnlyCollection<Pizza> pizzas = new[] { _pizza };

            return Task.FromResult(pizzas);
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