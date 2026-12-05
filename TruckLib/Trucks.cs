using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TruckLib;

public class RefrigeratedTruck : Truck
{
    public RefrigeratedTruck() { Name = "Рефрижератор"; Capacity = 20; }
    public override string Load() => "Завантаження продуктів у охолоджений кузов";
    public override string Drive() => "Їде з увімкненою холодильною установкою (-18°C)";
}

public class DumpTruck : Truck
{
    public DumpTruck() { Name = "Самоскид"; Capacity = 30; }
    public override string Load() => "Засипання сипучого вантажу (пісок, щебінь) у кузов";
    public override string Drive() => "Їде з піднятим кузовом заблокованим, вантаж закритий тентом";
}

public class ContainerTruck : Truck
{
    public ContainerTruck() { Name = "Контейнеровоз"; Capacity = 25; }
    public override string Load() => "Кран ставить контейнер на платформу";
    public override string Drive() => "Їде з закріпленим контейнером на платформі";
}
