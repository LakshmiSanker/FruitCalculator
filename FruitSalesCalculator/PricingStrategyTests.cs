
using Lakshmi_FruitSalesCalculator.Discount;
using Lakshmi_FruitSalesCalculator.Domain;
using Lakshmi_FruitSalesCalculator.Pricing;

namespace FruitSalesCalculator.Tests;

public class PricingStrategyTests
{
    [Fact]
    public void ApplePrice_ShouldBeCorrect()
    {
        // Arrange
        var apple = new Fruit(
    "Apple",
    2m,
    new PerKgPricing(),
    new NoDiscountStrategy());

        // Act
        var result = apple.CalculatePrice(3);

        // Assert
        Assert.Equal(6m, result);
    }

    [Fact]
    public void BananaPrice_ShouldBeCorrect()
    {
        // Arrange
        var banana = new Fruit(
    "Banana",
    0.3m,
    new PerItemPricing(),
    new NoDiscountStrategy());

        // Act
        var result = banana.CalculatePrice(10);

        // Assert
        Assert.Equal(3m, result);
    }

    [Fact]
    public void CherryDiscount_ShouldApply()
    {
        // Arrange
        var cherry = new Fruit(
     "Cherry",
     5m,
     new PerKgPricing(),
     new PercentageDiscountStrategy(
         threshold: 2,
         percentage: 0.10m));

        // Act
        var result = cherry.CalculatePrice(3);

        // Assert
        Assert.Equal(13.5m, result);
    }
}