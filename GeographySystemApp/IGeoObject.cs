using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//Сливець Ярослав К-27
//ст 88 (Завдання 4)      
//=== Інтерфейс ===

namespace GeographySystemApp
{
    interface IGeoObject
    {
        double X { get; set; }
        double Y { get; set; }
        string Name { get; set; }
        string Description { get; set; }
        void GetInfo();
    }

    class RiverI : IGeoObject
    {
        public double X { get; set; }
        public double Y { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public double FlowSpeed { get; set; }
        public double Length { get; set; }

        public RiverI(double x, double y, string name, string description, double flowSpeed, double length)
        {
            X = x;
            Y = y;
            Name = name;
            Description = description;
            FlowSpeed = flowSpeed;
            Length = length;
        }

        public void GetInfo()
        {
            Console.WriteLine($"Назва: {Name}");
            Console.WriteLine($"Координати: ({X}, {Y})");
            Console.WriteLine($"Опис: {Description}");
            Console.WriteLine($"Швидкість течії: {FlowSpeed} см/с");
            Console.WriteLine($"Загальна довжина: {Length} км");
        }
    }

    class MountainI : IGeoObject
    {
        public double X { get; set; }
        public double Y { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public double HighestPoint { get; set; }

        public MountainI(double x, double y, string name, string description, double highestPoint)
        {
            X = x;
            Y = y;
            Name = name;
            Description = description;
            HighestPoint = highestPoint;
        }

        public void GetInfo()
        {
            Console.WriteLine($"Назва: {Name}");
            Console.WriteLine($"Координати: ({X}, {Y})");
            Console.WriteLine($"Опис: {Description}");
            Console.WriteLine($"Найвища точка: {HighestPoint} м");
        }
    }
}
