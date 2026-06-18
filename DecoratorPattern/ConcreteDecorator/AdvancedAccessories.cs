using DecoratorPattern.AbstractDecorator;
using DecoratorPattern.BaseComponent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DecoratorPattern.ConcreteDecorator
{
    public class AdvancedAccessories : CarAccessoriesDecorator
    {
        public AdvancedAccessories(ICar car) : base(car) 
        { 

        }

        public override string GetDescription()
        {
            return base.GetDescription()+",Advanced Accessories Package";
        }

        public override double GetCost()
        {
            return base.GetCost() + 200000.0;
        }
    }
}
