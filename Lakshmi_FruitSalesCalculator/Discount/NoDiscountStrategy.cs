using Lakshmi_FruitSalesCalculator.Discount.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lakshmi_FruitSalesCalculator.Discount
{
    public class NoDiscountStrategy : IDiscountStrategy
    {
        public decimal Apply(decimal amount, decimal quantity)
        {
            return amount;
        }
        public string GetDescription()
        {
            return "No discount";
        }
    }
}
