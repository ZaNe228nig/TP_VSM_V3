using System;

namespace TeamProject
{
    internal class Person
    {
        private string name;
        private string surname;
        private DateTime birthDate;

        public Person(string name, string surname, DateTime birthDate)
        {
            this.name = name;
            this.surname = surname;
            this.birthDate = birthDate;
        }

        public Person()
        {
            name = "Сергей";
            surname = "Усеня";
            birthDate = new DateTime(2008, 11, 7);
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public string Surname
        {
            get { return surname; }
            set { surname = value; }
        }

        public DateTime BirthDate
        {
            get { return birthDate; }
            set { birthDate = value; }
        }

        public int BirthYear
        {
            get { return birthDate.Year; }
            set { birthDate = birthDate.AddYears(value - birthDate.Year); }
        }

        public override string ToString()
        {
            return $"Имя: {name}, Фамилия: {surname}, Дата рождения: {birthDate.ToShortDateString()}";
        }

        public virtual string ToShortString()
        {
            return $"{name} {surname}";
        }
    }
}
