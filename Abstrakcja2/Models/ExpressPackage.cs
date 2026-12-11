using System;
using System.Collections.Generic;
using System.Text;

namespace Abstrakcja2.Models
{
    internal class ExpressPackage : StandartPackage
    {
        public ExpressPackage(decimal Weight, string Zone) : base(Weight, Zone) { }
        public override decimal CalcBasePrice()
        {
            return base.CalcBasePrice() * 1.5m;
        }
        public override string GetName()
        {
            return "Paczka ekspresowa";
        }
    }
}
