using DecoratorPattern.AbstractDecorator;
using DecoratorPattern.BaseComponent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DecoratorPattern.ConcreteDecorator
{
    public class SportsAccessories : CarAccessoriesDecorator
    {
        public SportsAccessories(ICar car) : base(car)
        {

        }

        public override double GetCost()
        {
            return base.GetCost() + 300000.0;
        }

        public override string GetDescription()
        {
            return base.GetDescription() + ", Sports Accessories Package";
        }
    }
}
