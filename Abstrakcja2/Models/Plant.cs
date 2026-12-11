using System;
using System.Collections.Generic;
using System.Text;

namespace Abstrakcja2.Models
{
    public abstract class Plant
    {
        private int _wateringcount;
        public string Name { get; set; }
        public double Height { get; protected set; }
        protected Plant(string name, double height)
        {
            Name = name;
            Height = height;
        }
        public abstract void Photosynthesize();
        public virtual void Water()
        {
            _wateringcount++;
            Height += 0.5;
            Console.WriteLine($"{Name}: podlewanie nr {_wateringcount}, wysokosc {Height} cm");
        }
        public void info()
        {
            Console.WriteLine($"{Name} - roslina o wysokosci {Height} cm ");
        }
    }
}
