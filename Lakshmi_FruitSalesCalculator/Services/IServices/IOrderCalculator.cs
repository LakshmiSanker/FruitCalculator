using Lakshmi_FruitSalesCalculator.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lakshmi_FruitSalesCalculator.Services.IServices
{

    public interface IOrderCalculator
    {
        decimal CalculateTotal(Order order);
    }
}