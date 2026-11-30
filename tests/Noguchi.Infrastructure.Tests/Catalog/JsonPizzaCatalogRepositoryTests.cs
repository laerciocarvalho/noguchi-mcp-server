using Noguchi.Domain.Enums;
using Noguchi.Infrastructure.Catalog.Repositories;
using System.Text.Json.Nodes;

namespace Noguchi.Infrastructure.Tests.Catalog;

public class JsonPizzaCatalogRepositoryTests
{
    [Fact]
    public async Task GetAllAsync_ShouldReturnPizzasFromJsonFile()
    {
        // Arrange
        var filePath = CreateTemporaryJsonFile(CreateValidCatalogJson());

        try
        {
            var repository = new JsonPizzaCatalogRepository(filePath);

            // Act
            var result = await repository.GetAllAsync();

            // Assert
            Assert.Equal(2, result.Count);

            var marguerita = result.First(pizza => pizza.Id == "pizza-001");

            Assert.Equal("Marguerita", marguerita.Name);
            Assert.Equal(PizzaCategory.Traditional, marguerita.Category);
            Assert.Equal(3, marguerita.Ingredients.Count);

            var calabresa = result.First(pizza => pizza.Id == "pizza-002");

            Assert.Equal("Calabresa", calabresa.Name);
            Assert.Equal(PizzaCategory.Special, calabresa.Category);
            Assert.Equal(2, calabresa.Ingredients.Count);
        }
        finally
        {
            File.Delete(filePath);
        }
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnPizzaWhenIdExists()
    {
        // Arrange
        var filePath = CreateTemporaryJsonFile(CreateValidCatalogJson());

        try
        {
            var repository = new JsonPizzaCatalogRepository(filePath);

            // Act
            var result = await repository.GetByIdAsync("pizza-001");

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Marguerita", result.Name);
        }
        finally
        {
            File.Delete(filePath);
        }
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnNullWhenIdDoesNotExist()
    {
        // Arrange
        var filePath = CreateTemporaryJsonFile(CreateValidCatalogJson());

        try
        {
            var repository = new JsonPizzaCatalogRepository(filePath);

            // Act
            var result = await repository.GetByIdAsync("pizza-999");

            // Assert
            Assert.Null(result);
        }
        finally
        {
            File.Delete(filePath);
        }
    }

    [Fact]
    public async Task GetAllAsync_ShouldThrowWhenCategoryIsInvalid()
    {
        // Arrange
        var json = CreateValidCatalogJson().Replace("\"category\": \"Traditional\"", "\"category\": \"UltraPremium\"");

        var filePath = CreateTemporaryJsonFile(json);

        try
        {
            var repository = new JsonPizzaCatalogRepository(filePath);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidDataException>(() => repository.GetAllAsync());
        }
        finally
        {
            File.Delete(filePath);
        }
    }


    [Fact]
    public async Task GetAllAsync_ShouldThrowWhenPizzaHasNoIngredients()
    {
        // Arrange
        var document = JsonNode.Parse(CreateValidCatalogJson())!;

        document["pizzas"]![0]!["ingredients"] = new JsonArray();

        var json = document.ToJsonString();
        var filePath = CreateTemporaryJsonFile(json);

        try
        {
            var repository = new JsonPizzaCatalogRepository(filePath);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => repository.GetAllAsync());
        }
        finally
        {
            File.Delete(filePath);
        }
    }


    [Fact]
    public async Task GetAllAsync_ShouldThrowWhenPizzaNameIsMissing()
    {
        // Arrange
        var json = """
        {
            "pricing": [],
            "pizzas": [
                {
                    "id": "pizza-001",
                    "category": "Traditional",
                    "ingredients": ["Mussarela"]
                }
            ]
        }
        """;

        json = CreateValidCatalogJson().Replace("\"name\": \"Marguerita\",", "");

        var filePath = CreateTemporaryJsonFile(json);

        try
        {
            var repository = new JsonPizzaCatalogRepository(filePath);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidDataException>(() => repository.GetAllAsync());
        }
        finally
        {
            File.Delete(filePath);
        }
    }

    [Fact]
    public async Task GetPricingAsync_ShouldReturnPricesFromJsonFile()
    {
        // Arrange
        var filePath = CreateTemporaryJsonFile(CreateValidCatalogJson());

        try
        {
            var repository = new JsonPizzaCatalogRepository(filePath);

            // Act
            var result = await repository.GetPricingAsync();

            // Assert
            Assert.Equal(40.00m, result.GetPrice(PizzaCategory.Traditional, PizzaSize.Small));

            Assert.Equal(75.00m, result.GetPrice(PizzaCategory.Special, PizzaSize.Large));
        }
        finally
        {
            File.Delete(filePath);
        }
    }

    private static string CreateValidCatalogJson()
    {
        var pricing = new List<string>();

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

                pricing.Add(
                    $$"""
                    {
                        "category": "{{category}}",
                        "size": "{{size}}",
                        "amount": {{amount.ToString(System.Globalization.CultureInfo.InvariantCulture)}}
                    }
                    """);
            }
        }

        var pricingJson = string.Join(",", pricing);

        return $$"""
        {
            "pricing": [
                {{pricingJson}}
            ],
            "pizzas": [
                {
                    "id": "pizza-001",
                    "name": "Marguerita",
                    "category": "Traditional",
                    "ingredients": [
                        "Mussarela",
                        "Tomate",
                        "Manjericão"
                    ]
                },
                {
                    "id": "pizza-002",
                    "name": "Calabresa",
                    "category": "Special",
                    "ingredients": [
                        "Calabresa",
                        "Cebola"
                    ]
                }
            ]
        }
        """;
    }

    private static string CreateTemporaryJsonFile(string content)
    {
        var filePath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.json");

        File.WriteAllText(filePath, content);

        return filePath;
    }
}
