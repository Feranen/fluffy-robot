//using Abstrakcja2.Models;

//var Plants = new List<Plant>()
//{
//    new Fern(30),
//    new Cactus(12.5),
//};

//foreach (var plant in Plants)
//{
//    plant.info();
//    plant.Photosynthesize();
//    plant.Water();
//    plant.Water();
//}


using Abstrakcja2.Models;
using Abstrakcja2.Services;

ShippingService Service = new ShippingService();

Service.AddPackage(new StandartPackage(12m, "PL"));
Service.AddPackage(new ExpressPackage(11m, "EU"));
Service.AddPackage(new StandartPackage(12m, "Świat"));
Service.AddPackage(new Letter("PL"));
Service.AddPackage(new StandartPackage(16m, "PL"));

Service.PrintAll();

Console.WriteLine("-----------------");
Console.WriteLine(Service.GetTotal());