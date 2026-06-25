using Lakshmi_FruitSalesCalculator.Discount.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lakshmi_FruitSalesCalculator.Discount
{
    public class PercentageDiscountStrategy : IDiscountStrategy
    {
        private readonly decimal _threshold;
        private readonly decimal _percentage;

        public PercentageDiscountStrategy(
            decimal threshold,
            decimal percentage)
        {
            _threshold = threshold;
            _percentage = percentage;
        }

        public decimal Apply(decimal amount, decimal quantity)
        {
            if (quantity > _threshold)
            {
                return amount * (1 - _percentage);
            }

            return amount;
        }
        public string GetDescription()
        {
            return $"{_percentage:P0} discount over {_threshold}kg";
        }
    }
}
