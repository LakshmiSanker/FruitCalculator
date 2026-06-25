using Lakshmi_FruitSalesCalculator.Domain;
using Lakshmi_FruitSalesCalculator.Services;
using Lakshmi_FruitSalesCalculator.Services.IServices;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();
//Dependency Injection
services.AddSingleton<IOrderCalculator, OrderCalculator>();
services.AddSingleton<IFruitCatalog, FruitCatalog>();

var serviceProvider = services.BuildServiceProvider();

// Get the required services from the service provider
var calculator =
    serviceProvider.GetRequiredService<IOrderCalculator>();

var fruitCatalogService =
    serviceProvider.GetRequiredService<IFruitCatalog>();

var fruitCatalog =
    fruitCatalogService.GetFruits();
// Create an order
var order = new Order();

Console.WriteLine("Available Fruits");

foreach (var fruit in fruitCatalog)
{
    Console.WriteLine(
        $"{fruit.Key}. {fruit.Value.DisplayInfo}");
}

Console.WriteLine();

Console.Write("How many items do you want to order? ");

if (!int.TryParse(Console.ReadLine(), out int itemCount))
{
    Console.WriteLine("Invalid input");
    return;
}

for (int i = 0; i < itemCount; i++)
{
    Console.Write("Select fruit(1-3): ");

    if (!int.TryParse(Console.ReadLine(), out int fruitChoice))
    {
        Console.WriteLine("Invalid fruit");
        i--;
        continue;
    }

    if (!fruitCatalog.TryGetValue(
            fruitChoice,
            out var fruit))
    {
        Console.WriteLine("Fruit not found");
        i--;
        continue;
    }

    if (fruitChoice == 1)
    {
        Console.Write("Enter quantity/weight of Apple: ");
    }
    else if (fruitChoice == 2)
    {
        Console.Write("Enter quantity/weight of Banana: ");
    }
    else
    {
        Console.Write("Enter quantity/weight of Cherry: ");
    }

    if (!decimal.TryParse(
            Console.ReadLine(),
            out decimal quantity))
    {
        Console.WriteLine("Invalid quantity");
        i--;
        continue;
    }
    // Add the selected fruit and quantity to the order
    order.Items.Add(
        new OrderItem(
            fruit,
            quantity));
}
// Calculate the total cost of the order
var total =
    calculator.CalculateTotal(order);

Console.WriteLine();
Console.WriteLine($"Total Cost = ${total:F2}");