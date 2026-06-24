using Lakshmi_FruitSalesCalculator.Domain;
using Lakshmi_FruitSalesCalculator.Factory;
using Lakshmi_FruitSalesCalculator.Services;

namespace FruitSalesCalculator.Tests;

public class OrderCalculatorTests
{
    [Fact]
    public void OrderTotal_ShouldBeCorrect()
    {
        // Arrange
        var order = new Order();

        order.Items.Add(
            new OrderItem(
                FruitFactory.CreateApple(),
                3));

        order.Items.Add(
            new OrderItem(
                FruitFactory.CreateBanana(),
                10));

        var calculator = new OrderCalculator();

        // Act
        var result = calculator.CalculateTotal(order);

        // Assert
        Assert.Equal(9m, result);
    }
}