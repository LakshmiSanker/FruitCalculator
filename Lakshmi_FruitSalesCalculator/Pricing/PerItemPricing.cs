using Lakshmi_FruitSalesCalculator.Pricing.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lakshmi_FruitSalesCalculator.Pricing
{


    public class PerItemPricing : IPricing
    {
        public decimal CalculatePrice(decimal basePrice, decimal quantity)
        {
            return basePrice * quantity;
        }
    }
}
