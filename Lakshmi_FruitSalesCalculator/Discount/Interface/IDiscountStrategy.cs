using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lakshmi_FruitSalesCalculator.Discount.Interface
{
    public interface IDiscountStrategy
    {
        decimal Apply(decimal amount, decimal quantity);
        string GetDescription();
    }
}
