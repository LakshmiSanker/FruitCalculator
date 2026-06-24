using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lakshmi_FruitSalesCalculator.Domain
{
    public class OrderItem
    {
        public Fruit Fruit { get; }
        public decimal Quantity { get; }

        public OrderItem(
            Fruit fruit,
            decimal quantity)
        {
            Fruit = fruit;
            Quantity = quantity;
        }
    }
}
