using Lakshmi_FruitSalesCalculator.Discount.Interface;
using Lakshmi_FruitSalesCalculator.Pricing.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lakshmi_FruitSalesCalculator.Domain
{
    public class Fruit
    {
        public string Name { get; }

        public decimal BasePrice { get; }

        public IPricing PricingStrategy { get; }

        public IDiscountStrategy DiscountStrategy { get; }

        public Fruit(
            string name,
            decimal basePrice,
            IPricing pricingStrategy,
            IDiscountStrategy discountStrategy)
        {
            Name = name;
            BasePrice = basePrice;
            PricingStrategy = pricingStrategy;
            DiscountStrategy = discountStrategy;
        }

        public decimal CalculatePrice(decimal quantity)
        {
            var baseAmount =
                PricingStrategy.CalculatePrice(
                    BasePrice,
                    quantity);

            return DiscountStrategy.Apply(
                baseAmount,
                quantity);
        }

        public string DisplayInfo =>
    $"{Name} | " +
    $"{PricingStrategy.GetDescription(BasePrice)} | " +
    $"{DiscountStrategy.GetDescription()}";
    }
}
    