
-----****Fruit Sales Calculator****------

This application is a .NET 9 console application called Fruit Sales Calculator.It is designed to calculate the total cost of fruit orders using different pricing and discount strategies.
The system supports multiple fruit types with different pricing models and is designed to be easily extensible for future pricing rules, discounts, and fruit types.

Design Decisions:
------------------
Domain: Fruit, Order, OrderItem
Pricing: IPricing, PerKgPricing, PerItemPricing
Discount: IDiscountStrategy,NoDiscountStrategy, PercentageDiscountStrategy
Factory: FruitFactory
Services:  IOrderCalculator,OrderCalculator,IFruitCatalog,FruitCatalog

Each class has a single responsibility. The solution separates pricing calculations from discount calculations because they represent different business concerns.

### Pricing 

Pricing determine how the base cost of a fruit is calculated.

Examples:

- Per kilogram pricing
- Per item pricing

### Discount Strategy

Discount strategies determine whether a discount should be applied after the base price has been calculated.

Examples:

- No discount
- Percentage discount
- Buy 1 Get 1 (future enhancement)
- Loyalty discount (future enhancement)

Separating these responsibilities allows pricing models and discount rules to evolve independently without modifying existing code.

For example:

- Apple uses Per Kg pricing with no discount.
- Banana uses Per Item pricing with no discount.
- Cherry uses Per Kg pricing with a percentage discount.

This design follows the Single Responsibility Principle and makes the application easier to extend.


Design Patterns Used
--------------------

1. Strategy Pattern

### 1.Pricing Strategies - The Strategy Pattern is used to encapsulate pricing behaviour.
Implementations:

- PerKgPricingStrategy
- PerItemPricingStrategy

Each pricing strategy is responsible for calculating the base price of a fruit.

Benefits:

- Eliminates conditional logic
- Supports Open/Closed Principle
- Allows new pricing models to be added easily
- Improves testability


## 2. Discount Strategy - Discounts are implemented as separate strategies.
Implementations:

- NoDiscountStrategy
- PercentageDiscountStrategy

Discounts are applied after the base price has been calculated.

Benefits:

- Separates discount logic from pricing logic
- Allows promotional rules to change independently
- Supports future discount types without modifying existing code




2. Factory Pattern

The Factory Pattern is used to centralize fruit creation.
The factory is responsible for:

- Assigning base prices
- Assigning pricing strategies
- Assigning discount strategies

Benefits:

- Centralized fruit configuration
- Easier maintenance
- Reduces duplication


3. Dependency Injection

Dependency Injection is used to decouple application services from concrete implementations.

Registered services:

IOrderCalculator
IFruitCatalog


Benefits:

- Improved testability
- Reduced coupling
- Easier future enhancements
- Aligns with modern .NET development practices



4.SOLID Principles Applied

-> Single Responsibility Principle (SRP)
    Each class has one responsibility:
    Fruit → Fruit data
    Pricing Strategies → Pricing calculations
    Discount Strategies → Discount calculation
    Order Calculator → Total calculations
    Factory → Fruit creation
-> Open/Closed Principle (OCP)
    The system is open for extension but closed for modification:
    New pricing and discount strategies can be added without changing existing code.
    New fruit types can be added without modifying existing classes.
-> Liskov Substitution Principle (LSP)
    Pricing  and discount strategies can be substituted without affecting the correctness of the program.
    Any class that implements IPricing can be used interchangeably.
-> Interface Segregation Principle (ISP)
    Clients depend on specific interfaces rather than a general one.
    Each pricing and discount strategy has its own interface, allowing clients to depend only on what they need.
-> Dependency Inversion Principle (DIP)
    High-level modules (OrderCalculator) do not depend on low-level modules (specific pricing strategies).
    Both depend on abstractions (IPricing).
    This allows for greater flexibility and easier testing.



# Testing 
------------------------------------------------
Unit tests were implemented using xUnit.

The following scenarios are covered:

### Pricing Tests

- Apple pricing calculation
- Banana pricing calculation
- Cherry pricing calculation

### Discount Tests

- Cherry discount application
- Discount threshold validation

### Order Tests

- Multiple fruit orders
- Total order calculation



# Display Information
-----------------------------------------------------------
Fruit information displayed in the console is generated dynamically from the configured pricing and discount strategies.

Example:

1. Apple  | $2.00 per kg | No discount
2. Banana | $0.30 per item | No discount
3. Cherry | $5.00 per kg | 10% discount over 2kg

This approach avoids duplicating business rules in display text and ensures that displayed information remains consistent with the actual pricing logic.




 Extending the System
 --------------------
1. can be extended by adding new pricing and discount strategies or fruit types without modifying existing code.

 Example1: add a new FRUIT type
 ADD a new class that implements the IPricing interface and update the FruitFactory to include the new fruit type.No changes are required to existing pricing logic. This design allows for easy maintenance and scalability as the business requirements evolve.

 Example2: Adding a New Discount Type like seasonal discount
 add a new class that implements the IDiscountStrategy interface and update the FruitFactory to include the new discount type. No changes are required to existing discount logic. This design allows for easy maintenance and scalability as the business requirements evolve.
 
 Example3: Adding a new pricing strategy 
 add a new class that implements the IPricing interface and update the FruitFactory to include the new pricing strategy. No changes are required to existing pricing logic. This design allows for easy maintenance and scalability as the business requirements evolve.

2. Loading Fruit Configuration from a Database

The current solution uses a factory for simplicity.

In future, fruit configuration could be loaded from:

- Database
- Configuration files
without changing the pricing or discount implementations.

3. create a UI for the application to allow users to select fruits, enter quantities, and view the total cost with applied discounts. This could be a web application or a desktop application.

