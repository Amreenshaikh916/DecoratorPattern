using DecoratorPattern.BaseComponent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DecoratorPattern.ConcreteComponents
{
    public class LuxuryCar : ICar
    {
        public double GetCost()
        {
            return 2000000;
        }

        public string GetDescription()
        {
            return "Luxury Car";
        }
    }
}
