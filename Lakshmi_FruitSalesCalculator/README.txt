
-----****Fruit Sales Calculator****------

This application is a .NET 9 console application called Fruit Sales.It is designed to calculate the total cost of fruit orders using different pricing strategies.
The system supports multiple fruit types with different pricing models and is designed to be easily extensible for future pricing rules, discounts, and fruit types.

Design Decisions:
------------------
Domain: Fruit, Order, OrderItem
Pricing: IPricing, PerKgPricing, PerItemPricing, DiscountPerKgPricing
Factory: FruitFactory
Services:  OrderCalculator

Each class has a single responsibility

Design Patterns Used
--------------------

1. Strategy Pattern

Different fruits may use different pricing rules like Per kilogram pricing,Per item pricing,Discount pricing,Future promotional pricing.
Instead of embedding pricing logic inside the Fruit class, pricing behaviour is encapsulated inside strategy classes.
Benefits are:
Follows Open/Closed Principle
Easy to add new pricing models
Reduces conditional logic
Improves testability

2. Factory Pattern

Fruit creation is centralized in one location. Instead of creating fruits throughout the application.
Benefits are:
Centralized configuration
Easier maintenance
Simplifies future changes

3.SOLID Principles Applied

-> Single Responsibility Principle (SRP)
    Each class has one responsibility:
    Fruit → Fruit data
    Pricing Strategies → Pricing calculations
    Order Calculator → Total calculations
    Factory → Fruit creation
-> Open/Closed Principle (OCP)
    The system is open for extension but closed for modification:
    New pricing strategies can be added without changing existing code.
    New fruit types can be added without modifying existing classes.
-> Liskov Substitution Principle (LSP)
    Pricing strategies can be substituted without affecting the correctness of the program.
    Any class that implements IPricing can be used interchangeably.
-> Interface Segregation Principle (ISP)
    Clients depend on specific interfaces rather than a general one.
    Each pricing strategy has its own interface, allowing clients to depend only on what they need.
-> Dependency Inversion Principle (DIP)
    High-level modules (OrderCalculator) do not depend on low-level modules (specific pricing strategies).
    Both depend on abstractions (IPricing).
    This allows for greater flexibility and easier testing.

 Extending the System
 --------------------
 can be extended by adding new pricing strategies or fruit types without modifying existing code.

 Example1: add a new FRUIT type
 ADD a new class that implements the IPricing interface and update the FruitFactory to include the new fruit type.No changes are required to existing pricing logic. This design allows for easy maintenance and scalability as the business requirements evolve.

 Example2: Adding a New Discount Type like seasonal discount
 add a new class that implements the IPricing interface to represent the seasonal discount. This new pricing strategy can be applied to any fruit without modifying existing code, demonstrating the flexibility of the design.
 This would allow dynamic discounts during promotional periods.





