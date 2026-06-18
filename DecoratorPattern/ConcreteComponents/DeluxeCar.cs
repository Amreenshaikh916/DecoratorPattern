using DecoratorPattern.BaseComponent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DecoratorPattern.ConcreteComponents
{
    public class DeluxeCar : ICar
    {
        public double GetCost()
        {
            return 1300000;
        }

        public string GetDescription()
        {
            return "Deluxe Car";
        }
    }
}
