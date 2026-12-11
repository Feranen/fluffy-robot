using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Abstrakcja2.Models
{
    public abstract class Package
    {
        public decimal Weight { get; set; }
        public string Zone { get; protected set; } = string.Empty;
        public Package(decimal Weight, string Zone)
        {
            this.Weight = Weight;
            this.Zone = Zone;
        }

        public abstract string GetName();
        public abstract decimal CalcBasePrice();
        public virtual decimal GetZoneFee() {
            if (Zone == "EU") return 15;
            if (Zone == "Świat") return 25;
            return 0;
        }
        public decimal GetPrice() { return CalcBasePrice() + GetZoneFee(); }
        public override string ToString()
        {
            return $"{GetName()}, {Weight} kg, {Zone}: {GetZoneFee()} zł";
        }

    }
}
