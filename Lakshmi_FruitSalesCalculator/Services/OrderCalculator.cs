using Lakshmi_FruitSalesCalculator.Domain;
using Lakshmi_FruitSalesCalculator.Services.IServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lakshmi_FruitSalesCalculator.Services
{
    public class OrderCalculator : IOrderCalculator
    {
        public decimal CalculateTotal(Order order)
        {
            return order.Items.Sum(
                x => x.Fruit.CalculatePrice(x.Quantity));
        }
    }
}
