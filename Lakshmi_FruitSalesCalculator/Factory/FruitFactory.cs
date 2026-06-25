using Lakshmi_FruitSalesCalculator.Discount;
using Lakshmi_FruitSalesCalculator.Domain;
using Lakshmi_FruitSalesCalculator.Pricing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lakshmi_FruitSalesCalculator.Factory
{
    public static class FruitFactory
    {
        public static Fruit CreateApple()
        {
            return new Fruit(
                "Apple",
                2.00m,
                new PerKgPricing(),
                new NoDiscountStrategy());
        }

        public static Fruit CreateBanana()
        {
            return new Fruit(
                "Banana",
                0.30m,
                new PerItemPricing(),
                new NoDiscountStrategy());
        }

        public static Fruit CreateCherry()
        {
            return new Fruit(
                "Cherry",
                5.00m,
                new PerKgPricing(),
                new PercentageDiscountStrategy(
                    threshold: 2,
                    percentage: 0.10m));
        }
    }
}