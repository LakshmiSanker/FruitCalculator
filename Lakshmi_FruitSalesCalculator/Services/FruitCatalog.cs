using Lakshmi_FruitSalesCalculator.Domain;
using Lakshmi_FruitSalesCalculator.Factory;
using Lakshmi_FruitSalesCalculator.Services.IServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lakshmi_FruitSalesCalculator.Services
{
    public class FruitCatalog : IFruitCatalog
    {
        public Dictionary<int, Fruit> GetFruits()
        {
            return new Dictionary<int, Fruit>
        {
            { 1, FruitFactory.CreateApple() },
            { 2, FruitFactory.CreateBanana() },
            { 3, FruitFactory.CreateCherry() }
        };
        }
    }
}