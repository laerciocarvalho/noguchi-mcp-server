using Noguchi.Domain.ValueObjects;

namespace Noguchi.Domain.Tests.ValueObjects;

public class IngredientTests
{
    [Theory]
    [InlineData("Cebola", "cebola")]
    [InlineData(" CEBOLA ", "cebola")]
    [InlineData("Orégano", "oregano")]
    [InlineData("Mussarela", "mussarela")]
    public void Constructor_ShouldNormalizeName(string input, string expected)
    {
        // Arrange & Act
        var ingredient = new Ingredient(input);

        // Assert
        Assert.Equal(expected, ingredient.NormalizedName);
    }

    [Fact]
    public void TwoIngredientsWithSameNormalizedName_ShouldBeEqual()
    {
        // Arrange
        var first = new Ingredient("Cebola");
        var second = new Ingredient(" CEBOLA ");

        // Assert
        Assert.Equal(first, second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
    }

    [Fact]
    public void Constructor_ShouldThrowWhenNameIsEmpty()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => new Ingredient(" "));
    }
}
