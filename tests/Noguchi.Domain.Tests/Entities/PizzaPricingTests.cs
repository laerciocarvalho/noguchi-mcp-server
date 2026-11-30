using Noguchi.Domain.Entities;
using Noguchi.Domain.Enums;
using Noguchi.Domain.ValueObjects;
using Xunit;

namespace Noguchi.Domain.Tests.Entities;

public class PizzaPricingTests
{
    [Fact]
    public void Constructor_WithCompletePricingMatrix_ShouldCreatePizzaPricing()
    {
        // Arrange
        var prices = CreateCompletePriceList();

        // Act
        var pricing = new PizzaPricing(prices);

        // Assert
        Assert.Equal(18, pricing.Prices.Count);
    }

    [Fact]
    public void Constructor_WithMissingCombination_ShouldThrowArgumentException()
    {
        // Arrange
        var prices = CreateCompletePriceList();
        prices.RemoveAt(0);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new PizzaPricing(prices));
    }

    [Fact]
    public void Constructor_WithDuplicatedCombination_ShouldThrowArgumentException()
    {
        // Arrange
        var prices = CreateCompletePriceList();
        prices.Add(prices[0]);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new PizzaPricing(prices));
    }

    [Fact]
    public void GetPrice_WithExistingCombination_ShouldReturnCorrectAmount()
    {
        // Arrange
        var pricing = new PizzaPricing(CreateCompletePriceList());

        // Act
        var amount = pricing.GetPrice(PizzaCategory.Traditional, PizzaSize.Small);

        // Assert
        Assert.Equal(40.00m, amount);
    }

    private static List<PizzaPrice> CreateCompletePriceList()
    {
        var prices = new List<PizzaPrice>();

        foreach (var category in Enum.GetValues<PizzaCategory>())
        {
            foreach (var size in Enum.GetValues<PizzaSize>())
            {
                prices.Add(new PizzaPrice(category, size, 40.00m));
            }
        }

        return prices;
    }
}