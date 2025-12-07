using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//Сливець Ярослав К-27
//ст 38 (Завдання 3)

namespace CurrencyConverterApp
{
    class Converter
    {
        public decimal UsdRate { get; set; }
        public decimal EurRate { get; set; }

        public Converter(decimal usdRate, decimal eurRate)
        {
            UsdRate = usdRate;
            EurRate = eurRate;
        }

        public decimal UahToUsd(decimal uah) => uah / UsdRate;
        public decimal UahToEur(decimal uah) => uah / EurRate;

        public decimal UsdToUah(decimal usd) => usd * UsdRate;
        public decimal EurToUah(decimal eur) => eur * EurRate;
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.Write("Введіть курс USD → UAH: ");
            decimal usdRate = decimal.Parse(Console.ReadLine());

            Console.Write("Введіть курс EUR → UAH: ");
            decimal eurRate = decimal.Parse(Console.ReadLine());

            Converter converter = new Converter(usdRate, eurRate);

            while (true)
            {
                Console.WriteLine("\n=== МЕНЮ КОНВЕРТАЦІЇ ===");
                Console.WriteLine("1 — UAH → USD");
                Console.WriteLine("2 — UAH → EUR");
                Console.WriteLine("3 — USD → UAH");
                Console.WriteLine("4 — EUR → UAH");
                Console.WriteLine("0 — Вихід");
                Console.Write("Ваш вибір: ");

                string choice = Console.ReadLine();
                if (choice == "0") break;

                Console.Write("Введіть суму: ");
                decimal amount = decimal.Parse(Console.ReadLine());

                switch (choice)
                {
                    case "1":
                        Console.WriteLine($"UAH → USD: {converter.UahToUsd(amount):F2}");
                        break;

                    case "2":
                        Console.WriteLine($"UAH → EUR: {converter.UahToEur(amount):F2}");
                        break;

                    case "3":
                        Console.WriteLine($"USD → UAH: {converter.UsdToUah(amount):F2}");
                        break;

                    case "4":
                        Console.WriteLine($"EUR → UAH: {converter.EurToUah(amount):F2}");
                        break;

                    default:
                        Console.WriteLine("Невірний вибір!");
                        break;
                }
            }
        }
    }
}
