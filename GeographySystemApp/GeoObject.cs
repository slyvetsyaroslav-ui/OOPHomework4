using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//Сливець Ярослав К-27
//ст 88 (Завдання 4)      
//=== Абстрактний клас ===

namespace GeographySystemApp
{
    abstract class GeoObject
    {
        public double X { get; set; }
        public double Y { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        public GeoObject(double x, double y, string name, string description)
        {
            X = x;
            Y = y;
            Name = name;
            Description = description;
        }

        public virtual void GetInfo()
        {
            Console.WriteLine($"Назва: {Name}");
            Console.WriteLine($"Координати: ({X}, {Y})");
            Console.WriteLine($"Опис: {Description}");
        }
    }

    class River : GeoObject
    {
        public double FlowSpeed { get; set; }
        public double Length { get; set; }

        public River(double x, double y, string name, string description, double flowSpeed, double length)
            : base(x, y, name, description)
        {
            FlowSpeed = flowSpeed;
            Length = length;
        }

        public override void GetInfo()
        {
            base.GetInfo();
            Console.WriteLine($"Швидкість течії: {FlowSpeed} см/с");
            Console.WriteLine($"Загальна довжина: {Length} км");
        }
    }

    class Mountain : GeoObject
    {
        public double HighestPoint { get; set; }

        public Mountain(double x, double y, string name, string description, double highestPoint)
            : base(x, y, name, description)
        {
            HighestPoint = highestPoint;
        }

        public override void GetInfo()
        {
            base.GetInfo();
            Console.WriteLine($"Найвища точка: {HighestPoint} м");
        }
    }
}
