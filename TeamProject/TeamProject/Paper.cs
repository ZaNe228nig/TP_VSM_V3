using System;

namespace TeamProject
{
    class Paper
    {
        public string Title { get; set; }
        public Person Author { get; set; }
        public DateTime Date { get; set; }

        public Paper(string title, Person author, DateTime date)
        {
            Title = title;
            Author = author;
            Date = date;
        }

        public Paper()
        {
            Title = "Без названия";
            Author = new Person();
            Date = new DateTime(2026, 1, 1);
        }

        public virtual object DeepCopy()
        {
            return new Paper(Title, (Person)Author.DeepCopy(), Date);
        }

        public override string ToString()
        {
            return "Название: " + Title + ", автор: " + Author.ToString() +
                   ", дата публикации: " + Date.ToShortDateString();
        }
    }
}