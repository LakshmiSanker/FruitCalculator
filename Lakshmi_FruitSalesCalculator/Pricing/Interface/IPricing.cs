using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lakshmi_FruitSalesCalculator.Pricing.Interface
{
    public interface IPricing
    {
        decimal CalculatePrice(decimal basePrice, decimal quantity);
        string GetDescription(decimal basePrice);
    }
}
