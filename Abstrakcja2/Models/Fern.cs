using System;
using System.Collections.Generic;
using System.Text;

namespace Abstrakcja2.Models
{
    public class Fern : Plant
    {
        public Fern(double height) : base("Paproć", height) { }
        public override void Photosynthesize()
        {
            Console.WriteLine($"Paproć preprowadza fotosynteze w cieniu");
        }
    }
}
