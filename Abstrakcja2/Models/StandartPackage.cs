using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Abstrakcja2.Models
{
    internal class StandartPackage : Package
    {
        public StandartPackage(decimal Weight, string Zone) : base(Weight, Zone) { }
        public override decimal CalcBasePrice()
        {
            return 10 + Weight * 2;
        }
        public override string GetName()
        {
            return "Paczka standardowa";
        }
    }
}
