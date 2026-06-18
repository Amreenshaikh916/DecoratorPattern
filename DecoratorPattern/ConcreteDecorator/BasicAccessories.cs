using DecoratorPattern.AbstractDecorator;
using DecoratorPattern.BaseComponent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DecoratorPattern.ConcreteDecorator
{
    public class BasicAccessories : CarAccessoriesDecorator
    {
        public BasicAccessories(ICar car) : base(car) 
        { 

        }

        public override double GetCost()
        {
            return base.GetCost() + 100000.0 ;
        }

        public override string GetDescription()
        {
            return base.GetDescription() + ",Basic Accessories Package";
        }
    }
}
