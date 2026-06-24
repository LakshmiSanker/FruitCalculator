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
        public IPricing Pricing { get; }

        public Fruit(
            string name,
            decimal basePrice,
            IPricing pricing)
        {
            Name = name;
            BasePrice = basePrice;
            Pricing = pricing;
        }

        public decimal CalculatePrice(decimal quantity)
        {
            return Pricing.CalculatePrice(BasePrice, quantity);
        }
    }
}
