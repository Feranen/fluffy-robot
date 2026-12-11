using Abstrakcja2.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Abstrakcja2.Services
{
    public class ShippingService
    {
        public List<Package> Packages = new List<Package>();
        public void AddPackage(Package package)
        {
            Packages.Add(package);
        }
        public void PrintAll()
        {
            foreach (var item in Packages)
            {
                Console.WriteLine(item);
            }
        }
        public decimal GetTotal()
        {
            decimal total = 0m;
            foreach (var item in Packages)
            {
                total += item.GetPrice();
            }
            return total;
        }
    }
}
