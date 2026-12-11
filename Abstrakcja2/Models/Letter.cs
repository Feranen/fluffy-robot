using System;
using System.Collections.Generic;
using System.Text;

namespace Abstrakcja2.Models
{
    internal class Letter : Package
    {
        public Letter(string Zone) : base(0.1m, Zone) { }
        public override decimal CalcBasePrice()
        {
            return 4.5m;
        }
        public override string GetName()
        {
            return "List";
        }
        public override decimal GetZoneFee()
        {
            if (Zone == "EU") return 3;
            if (Zone == "Świat") return 6;
            return 0;
        }
    }
}
