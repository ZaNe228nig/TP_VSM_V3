using System;

namespace TeamProject
{
    class Program
    {
        static void Main()
        {
            ResearchTeam team = new ResearchTeam("ООП", "КБИП", 101, TimeFrame.TwoYears);
            Console.WriteLine("1. Краткая информация:");
            Console.WriteLine(team.ToShortString());
            Console.WriteLine();

            Console.WriteLine("2. Значения индексатора:");
            Console.WriteLine("TimeFrame.Year: " + team[TimeFrame.Year]);
            Console.WriteLine("TimeFrame.TwoYears: " + team[TimeFrame.TwoYears]);
            Console.WriteLine("TimeFrame.Long: " + team[TimeFrame.Long]);
            Console.WriteLine();

            team.Topic = "Машинное обучение";
            team.Organization = "КБИП";
            team.RegNumber = 202;
            team.Duration = TimeFrame.Long;
            team.Papers = new Paper[]
            {
                new Paper("ООП", new Person("Пётр", "Петров", new DateTime(1985, 5, 20)), new DateTime(2023, 3, 15))
            };
            Console.WriteLine("3. Полная информация:");
            Console.WriteLine(team.ToString());
            Console.WriteLine();

            team.AddPapers(
                new Paper("Глубокое обучение", new Person("Анна", "Сидорова", new DateTime(1990, 8, 12)), new DateTime(2024, 6, 1)),
                new Paper("Обработка текстов", new Person("Олег", "Козлов", new DateTime(1988, 1, 30)), new DateTime(2022, 11, 9))
            );
            Console.WriteLine("4. После добавления публикаций:");
            Console.WriteLine(team.ToString());
            Console.WriteLine();

            Console.WriteLine("5. Последняя публикация:");
            Console.WriteLine(team.LastPaper);
            Console.WriteLine();

            Console.WriteLine("6. Сравнение массивов типа Paper");
            Console.WriteLine("Введите число строк и число столбцов через пробел, запятую или точку с запятой (например: 300 400):");
            string input = Console.ReadLine();
            string[] parts = input.Split(' ', ',', ';');
            int nrow = int.Parse(parts[0]);
            int ncolumn = int.Parse(parts[1]);

            Paper[] oneDim = new Paper[nrow * ncolumn];
            for (int i = 0; i < oneDim.Length; i++)
            {
                oneDim[i] = new Paper();
            }

            Paper[,] rect = new Paper[nrow, ncolumn];
            for (int i = 0; i < nrow; i++)
            {
                for (int j = 0; j < ncolumn; j++)
                {
                    rect[i, j] = new Paper();
                }
            }

            Paper[][] jagged = new Paper[nrow][];
            for (int i = 0; i < nrow; i++)
            {
                jagged[i] = new Paper[ncolumn];
                for (int j = 0; j < ncolumn; j++)
                {
                    jagged[i][j] = new Paper();
                }
            }

            int start = Environment.TickCount;
            for (int i = 0; i < oneDim.Length; i++)
            {
                oneDim[i].Title = "Новая публикация";
            }
            int timeOneDim = Environment.TickCount - start;

            start = Environment.TickCount;
            for (int i = 0; i < nrow; i++)
            {
                for (int j = 0; j < ncolumn; j++)
                {
                    rect[i, j].Title = "Новая публикация";
                }
            }
            int timeRect = Environment.TickCount - start;

            start = Environment.TickCount;
            for (int i = 0; i < nrow; i++)
            {
                for (int j = 0; j < ncolumn; j++)
                {
                    jagged[i][j].Title = "Новая публикация";
                }
            }
            int timeJagged = Environment.TickCount - start;

            Console.WriteLine();
            Console.WriteLine("Число строк nrow: " + nrow);
            Console.WriteLine("Число столбцов ncolumn: " + ncolumn);
            Console.WriteLine("Время для одномерного массива: " + timeOneDim + " мс");
            Console.WriteLine("Время для двумерного прямоугольного массива: " + timeRect + " мс");
            Console.WriteLine("Время для двумерного ступенчатого массива: " + timeJagged + " мс");
        }
    }
}
