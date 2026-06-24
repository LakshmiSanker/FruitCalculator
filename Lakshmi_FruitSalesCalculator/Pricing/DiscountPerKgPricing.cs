using Lakshmi_FruitSalesCalculator.Pricing.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lakshmi_FruitSalesCalculator.Pricing
{
    public class DiscountPerKgPricing : IPricing
    {
        private readonly decimal _discountThreshold;
        private readonly decimal _discountPercentage;

        public DiscountPerKgPricing(
            decimal discountThreshold,
            decimal discountPercentage)
        {
            _discountThreshold = discountThreshold;
            _discountPercentage = discountPercentage;
        }

        public decimal CalculatePrice(decimal basePrice, decimal quantity)
        {
            var total = basePrice * quantity;

            if (quantity > _discountThreshold)
            {
                total *= (1 - _discountPercentage);
            }

            return total;
        }
    }
}
