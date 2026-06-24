
using Lakshmi_FruitSalesCalculator.Domain;
using Lakshmi_FruitSalesCalculator.Factory;
using Lakshmi_FruitSalesCalculator.Services;

var order = new Order();

Console.WriteLine("==================================");
Console.WriteLine(" Fruit Sales Calculator");
Console.WriteLine("==================================");

Console.WriteLine("Available Fruits");
Console.WriteLine("1. Apple ($2.00 per kg)");
Console.WriteLine("2. Banana ($0.30 per item)");
Console.WriteLine("3. Cherry ($5.00 per kg, 10% discount over 2kg)");
Console.WriteLine();

Console.Write("How many different fruit orders? ");

if (!int.TryParse(Console.ReadLine(), out int numberOfOrders))
{
    Console.WriteLine("Invalid input");
    return;
}

for (int i = 0; i < numberOfOrders; i++)
{
    Console.WriteLine();
    Console.Write($"Select fruit (1-3) for item {i + 1}: ");

    if (!int.TryParse(Console.ReadLine(), out int fruitChoice))
    {
        Console.WriteLine("Invalid fruit selection");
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
    else {
        Console.Write("Enter quantity/weight of Cherry: ");
    }


    if (!decimal.TryParse(Console.ReadLine(), out decimal quantity))
    {
        Console.WriteLine("Invalid quantity");
        i--;
        continue;
    }

    Fruit fruit;

    switch (fruitChoice)
    {
        case 1:
            fruit = FruitFactory.CreateApple();
            break;

        case 2:
            fruit = FruitFactory.CreateBanana();
            break;

        case 3:
            fruit = FruitFactory.CreateCherry();
            break;

        default:
            Console.WriteLine("Fruit not found");
            i--;
            continue;
    }

    order.Items.Add(new OrderItem(fruit, quantity));
}

var calculator = new OrderCalculator();
var total = calculator.CalculateTotal(order);

Console.WriteLine();
Console.WriteLine("Order Summary");
Console.WriteLine("------------------------------------");

foreach (var item in order.Items)
{
    var cost = item.Fruit.CalculatePrice(item.Quantity);

    Console.WriteLine(
        $"{item.Fruit.Name,-10} Qty:{item.Quantity,-5} Cost:${cost:F2}");
}

Console.WriteLine("------------------------------------");
Console.WriteLine($"Total Cost: ${total:F2}");