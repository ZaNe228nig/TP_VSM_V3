using System;

namespace TeamProject
{
    class Program
    {
        static void Main()
        {
            Team team1 = new Team("КБИП", 101);
            Team team2 = new Team("КБИП", 101);
            Console.WriteLine("1. Сравнение объектов Team:");
            Console.WriteLine("Ссылки равны: " + ReferenceEquals(team1, team2));
            Console.WriteLine("Объекты равны (==): " + (team1 == team2));
            Console.WriteLine("Хэш-код team1: " + team1.GetHashCode());
            Console.WriteLine("Хэш-код team2: " + team2.GetHashCode());
            Console.WriteLine();

            Console.WriteLine("2. Проверка исключения:");
            try
            {
                team1.RegNumber = 0;
            }
            catch (Exception e)
            {
                Console.WriteLine("Ошибка: " + e.Message);
            }
            Console.WriteLine();

            ResearchTeam rt = new ResearchTeam("Машинное обучение", "КБИП", 202, TimeFrame.Long);
            Person p1 = new Person("Сиега", "Сиегович", new DateTime(2008, 7, 11));
            Person p2 = new Person("ЧИшун", "Балдеевич", new DateTime(2007, 8, 12));
            Person p3 = new Person("МАджен", "Бурмалдеевич", new DateTime(2007, 1, 30));
            rt.AddMembers(p1, p2, p3);
            rt.AddPapers(
                new Paper("ООП", p1, DateTime.Now.AddMonths(-3)),
                new Paper("Глубокое обучение", p1, DateTime.Now.AddMonths(-8)),
                new Paper("Обработка текстов", p2, DateTime.Now.AddMonths(-18)),
                new Paper("Основы статистики", p2, DateTime.Now.AddMonths(-40))
            );
            Console.WriteLine("3. Данные ResearchTeam:");
            Console.WriteLine(rt.ToString());
            Console.WriteLine();

            Console.WriteLine("4. Свойство TeamInfo:");
            Console.WriteLine(rt.TeamInfo.ToString());
            Console.WriteLine();

            ResearchTeam copy = (ResearchTeam)rt.DeepCopy();
            rt.Topic = "Изменённая тема";
            rt.RegNumber = 999;
            ((Person)rt.Members[2]).Name = "Изменён";
            ((Paper)rt.Papers[0]).Title = "Изменённая публикация";
            Console.WriteLine("5. Копия (должна остаться прежней):");
            Console.WriteLine(copy.ToString());
            Console.WriteLine();
            Console.WriteLine("Исходный объект (после изменений):");
            Console.WriteLine(rt.ToString());
            Console.WriteLine();

            Console.WriteLine("6. Участники без публикаций:");
            foreach (Person member in rt.MembersWithoutPapers())
            {
                Console.WriteLine(member.ToString());
            }
            Console.WriteLine();

            Console.WriteLine("7. Публикации за последние 2 года:");
            foreach (Paper paper in rt.PapersLastYears(2))
            {
                Console.WriteLine(paper.ToString());
            }
            Console.WriteLine();

            Console.WriteLine("8. Участники с публикациями:");
            foreach (Person member in rt)
            {
                Console.WriteLine(member.ToString());
            }
            Console.WriteLine();

            Console.WriteLine("9. Участники с более чем одной публикацией:");
            foreach (Person member in rt.MembersWithManyPapers())
            {
                Console.WriteLine(member.ToString());
            }
            Console.WriteLine();

            Console.WriteLine("10. Публикации за последний год:");
            foreach (Paper paper in rt.PapersLastYear())
            {
                Console.WriteLine(paper.ToString());
            }
        }
    }
}