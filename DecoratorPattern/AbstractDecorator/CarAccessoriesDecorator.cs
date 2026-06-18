using DecoratorPattern.BaseComponent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DecoratorPattern.AbstractDecorator
{
    public abstract class CarAccessoriesDecorator : ICar
    {
        private ICar _car;
        public virtual double GetCost()
        {
            return _car.GetCost();
        }

        public virtual string GetDescription()
        {
            return _car.GetDescription();
        }

        public CarAccessoriesDecorator(ICar car)
        {
            _car = car;
        }
    }
}
