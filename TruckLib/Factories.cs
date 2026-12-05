using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TruckLib;

public abstract class TruckFactory
{
    public abstract Truck CreateTruck();

    public string Deliver()
    {
        Truck truck = CreateTruck();
        return truck.Name + " (" + truck.Capacity + " т)" + Environment.NewLine +
               truck.Load() + Environment.NewLine +
               truck.Drive();
    }
}

public class FoodCargoFactory : TruckFactory
{
    public override Truck CreateTruck() => new RefrigeratedTruck();
}

public class BulkCargoFactory : TruckFactory
{
    public override Truck CreateTruck() => new DumpTruck();
}

public class ContainerCargoFactory : TruckFactory
{
    public override Truck CreateTruck() => new ContainerTruck();
}