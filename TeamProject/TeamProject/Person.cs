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

        public override bool Equals(object obj)
        {
            if (obj == null || obj.GetType() != this.GetType())
            {
                return false;
            }
            Person other = (Person)obj;
            return name == other.name && surname == other.surname && birthDate == other.birthDate;
        }

        public static bool operator ==(Person a, Person b)
        {
            if (ReferenceEquals(a, null))
            {
                return ReferenceEquals(b, null);
            }
            return a.Equals(b);
        }

        public static bool operator !=(Person a, Person b)
        {
            return !(a == b);
        }

        public override int GetHashCode()
        {
            int hash = 17;
            hash = hash * 31 + name.GetHashCode();
            hash = hash * 31 + surname.GetHashCode();
            hash = hash * 31 + birthDate.GetHashCode();
            return hash;
        }

        public virtual object DeepCopy()
        {
            return new Person(name, surname, birthDate);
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