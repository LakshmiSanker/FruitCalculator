using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lakshmi_FruitSalesCalculator.Domain
{
    public class Order
    {
        public List<OrderItem> Items { get; } = new();
    }
}
