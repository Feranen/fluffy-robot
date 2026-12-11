using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;

namespace Abstrakcja2.Models
{
    public class Cactus : Plant
    {
        public Cactus(double height) : base("Kaktus", height) { }
        public override void Photosynthesize()
        {
            Console.WriteLine($"Kaktus przeprowadza proces forosyntezy w nocy");
        }
        public override void Water()
        {
            Console.WriteLine($"{Name}: Nie podlewaj mnie tak często");
        }
    }
}
