using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TruckLib;

public abstract class Truck
{
    public string Name { get; protected set; } = "";
    public int Capacity { get; protected set; }

    public abstract string Load();
    public abstract string Drive();
}
