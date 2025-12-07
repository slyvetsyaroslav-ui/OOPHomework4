using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//Сливець Ярослав К-27
//ст 88 (Завдання 4)

namespace GeographySystemApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("=== Абстрактний клас ===");
        GeoObject river1 = new River(10, 20, "Дніпро", "Велика річка України", 120, 2200);
        GeoObject mountain1 = new Mountain(50, 60, "Говерла", "Найвища гора України", 2061);

        river1.GetInfo();
        Console.WriteLine();
        mountain1.GetInfo();

        Console.WriteLine("\n=== Інтерфейс ===");
        IGeoObject river2 = new RiverI(15, 25, "Південний Буг", "Річка у центрі України", 90, 806);
        IGeoObject mountain2 = new MountainI(55, 65, "Бребенескул", "Друга за висотою гора Карпат", 2035);

        river2.GetInfo();
        Console.WriteLine();
        mountain2.GetInfo();
        }
    }
}
