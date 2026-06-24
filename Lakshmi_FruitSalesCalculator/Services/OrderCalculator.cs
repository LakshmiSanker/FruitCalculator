using Lakshmi_FruitSalesCalculator.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lakshmi_FruitSalesCalculator.Services
{
    public class OrderCalculator
    {
        public decimal CalculateTotal(Order order)
        {
            return order.Items.Sum(
                x => x.Fruit.CalculatePrice(x.Quantity));
        }
    }
}
