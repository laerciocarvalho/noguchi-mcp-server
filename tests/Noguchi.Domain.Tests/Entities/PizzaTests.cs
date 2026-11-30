using Noguchi.Domain.Entities;
using Noguchi.Domain.Enums;
using Noguchi.Domain.ValueObjects;

namespace Noguchi.Domain.Tests.Entities;

public class PizzaTests
{
    [Fact]
    public void Constructor_ShouldCreatePizzaWithValidData()
    {
        // Arrange
        var ingredients = new[]
        {
            new Ingredient("Mussarela"),
            new Ingredient("Tomate"),
            new Ingredient("Orégano")
        };

        // Act
        var pizza = new Pizza("pizza-marguerita", "Marguerita", PizzaCategory.Traditional, ingredients);

        // Assert
        Assert.Equal("pizza-marguerita", pizza.Id);
        Assert.Equal("Marguerita", pizza.Name);
        Assert.Equal(PizzaCategory.Traditional, pizza.Category);
        Assert.Equal(3, pizza.Ingredients.Count);
    }

    [Fact]
    public void Constructor_ShouldThrowWhenIngredientsAreEmpty()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => new Pizza("pizza-teste", "Pizza Teste", PizzaCategory.Traditional, Array.Empty<Ingredient>()));
    }

    [Fact]
    public void Constructor_ShouldRemoveDuplicateIngredients()
    {
        // Arrange
        var ingredients = new[]
        {
            new Ingredient("Cebola"),
            new Ingredient(" CEBOLA ")
        };

        // Act
        var pizza = new Pizza("pizza-teste", "Pizza Teste", PizzaCategory.Traditional, ingredients);

        // Assert
        Assert.Single(pizza.Ingredients);
    }
}