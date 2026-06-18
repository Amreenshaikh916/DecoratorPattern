using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DecoratorPattern.BaseComponent
{
    public interface ICar
    {
        public double GetCost();
        public string GetDescription();
    }
}
