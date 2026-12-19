using System;

namespace TeamProject
{
    class Program
    {
        static void Main()
        {
            ResearchTeam team = new ResearchTeam("Искусственный интеллект", "БГУИР", 101, TimeFrame.TwoYears);
            Console.WriteLine("1. Краткая информация:");
            Console.WriteLine(team.ToShortString());
            Console.WriteLine();

            Console.WriteLine("2. Значения индексатора:");
            Console.WriteLine("TimeFrame.Year: " + team[TimeFrame.Year]);
            Console.WriteLine("TimeFrame.TwoYears: " + team[TimeFrame.TwoYears]);
            Console.WriteLine("TimeFrame.Long: " + team[TimeFrame.Long]);
            Console.WriteLine();

            team.Topic = "Машинное обучение";
            team.Organization = "БНТУ";
            team.RegNumber = 202;
            team.Duration = TimeFrame.Long;
            team.Papers = new Paper[]
            {
new Paper("Нейронные сети", new Person("Пётр", "Петров", new DateTime(1985, 5, 20)), new DateTime(2023, 3, 15))
            };
            Console.WriteLine("3. Полная информация:");
            Console.WriteLine(team.ToString());
            Console.WriteLine();
        }
    }
}