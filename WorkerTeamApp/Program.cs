using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//Сливець Ярослав К-27
//ст. 37 (Завдання 2.2)

namespace WorkerTeamApp  
{

    abstract class Worker
    {
        public string Name { get; set; }
        public string Position { get; protected set; }
        public string WorkDay { get; protected set; } = "";

        public Worker(string name)
        {
            Name = name;
        }

        public void Call()
        {
            WorkDay += "Call; ";
        }

        public void WriteCode()
        {
            WorkDay += "WriteCode; ";
        }

        public void Relax()
        {
            WorkDay += "Relax; ";
        }

        public abstract void FillWorkDay();
    }

    class Developer : Worker
    {
        public Developer(string name) : base(name)
        {
            Position = "Розробник";
        }

        public override void FillWorkDay()
        {
            WriteCode();
            Call();
            Relax();
            WriteCode();
        }
    }

    class Manager : Worker
    {
        private Random rand = new Random();

        public Manager(string name) : base(name)
        {
            Position = "Менеджер";
        }

        public override void FillWorkDay()
        {
            int firstCalls = rand.Next(1, 11); // 1–10
            for (int i = 0; i < firstCalls; i++)
                Call();

            Relax();

            int secondCalls = rand.Next(1, 6); // 1–5
            for (int i = 0; i < secondCalls; i++)
                Call();
        }
    }

    class Team
    {
        public string Name { get; set; }
        private List<Worker> workers = new List<Worker>();

        public Team(string name)
        {
            Name = name;
        }

        public void AddWorker(Worker worker)
        {
            workers.Add(worker);
        }

        public void PrintTeam()
        {
            Console.WriteLine($"Команда: {Name}");
            Console.WriteLine("Співробітники:");
            foreach (var w in workers)
            {
                Console.WriteLine($" - {w.Name}");
            }
        }

        public void PrintDetailed()
        {
            Console.WriteLine($"Команда: {Name}");
            Console.WriteLine("Детальна інформація:");
            foreach (var w in workers)
            {
                Console.WriteLine($" - {w.Name} | {w.Position} | {w.WorkDay}");
            }
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            List<Team> teams = new List<Team>();

            while (true)
            {
                Console.WriteLine("\n=== МЕНЮ ===");
                Console.WriteLine("1 - Створити команду");
                Console.WriteLine("2 - Додати співробітника в команду");
                Console.WriteLine("3 - Показати інформацію про команду");
                Console.WriteLine("4 - Показати детальну інформацію про команду");
                Console.WriteLine("0 - Вихід");
                Console.Write("Ваш вибір: ");

                string input = Console.ReadLine();

                if (input == "0") break;

                switch (input)
                {
                    case "1":
                        Console.Write("Назва команди: ");
                        string teamName = Console.ReadLine();
                        teams.Add(new Team(teamName));
                        Console.WriteLine("Команда створена.");
                        break;

                    case "2":
                        if (teams.Count == 0)
                        {
                            Console.WriteLine("Спочатку створіть команду.");
                            break;
                        }

                        Console.WriteLine("Оберіть команду:");
                        for (int i = 0; i < teams.Count; i++)
                            Console.WriteLine($"{i + 1} - {teams[i].Name}");

                        int teamIndex = int.Parse(Console.ReadLine()) - 1;

                        Console.Write("Введіть ім'я співробітника: ");
                        string name = Console.ReadLine();

                        Console.WriteLine("Оберіть тип співробітника:");
                        Console.WriteLine("1 - Developer");
                        Console.WriteLine("2 - Manager");

                        string type = Console.ReadLine();

                        Worker worker = null;

                        if (type == "1")
                            worker = new Developer(name);
                        else if (type == "2")
                            worker = new Manager(name);

                        worker.FillWorkDay();

                        teams[teamIndex].AddWorker(worker);
                        Console.WriteLine("Співробітника додано.");
                        break;

                    case "3":
                        PrintTeams(teams, detailed: false);
                        break;

                    case "4":
                        PrintTeams(teams, detailed: true);
                        break;

                    default:
                        Console.WriteLine("Невідома команда.");
                        break;
                }
            }
        }

        static void PrintTeams(List<Team> teams, bool detailed)
        {
            if (teams.Count == 0)
            {
                Console.WriteLine("Команд немає.");
                return;
            }

            Console.WriteLine("Оберіть команду:");
            for (int i = 0; i < teams.Count; i++)
                Console.WriteLine($"{i+1} - {teams[i].Name}");

            int index = int.Parse(Console.ReadLine()) - 1;

            if (detailed)
                teams[index].PrintDetailed();
            else
                teams[index].PrintTeam();
        }
    }

}
