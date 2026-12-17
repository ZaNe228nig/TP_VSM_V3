using System;
using System.Collections.Generic;
using System.Text;

namespace TeamProject
{
    internal class Person
    {
        private string Name;
        private string Surname;
        private DateTime DateOfBirth;
        public Person(string Name, string Surname, DateTime DateOfBirth)
        {
            this.Name = Name;
            this.Surname = Surname;
            this.DateOfBirth = DateOfBirth;
        }
        public Person()
        {
            Name = "Сергей";
            Surname = "Усеня";
            DateOfBirth = new DateTime(2008, 11, 7);
        }
        public string name
        {
            get { return Name; }
            set { Name = value; }
        }
        public string surname
        {
            get { return Surname; }
            set { Surname = value; }
        }
        public DateTime dateofbirth
        {
            get {  return DateOfBirth; }
            set { DateOfBirth = value; }
        }
        public int BirthYear
        {
            get { return dateofbirth.Year; }
            set { dateofbirth = dateofbirth.AddYears(value = dateofbirth.Year); }
        }
        public override string ToString()
        {
            return $"Имя: {Name}, Фамилия: {Surname}, Дата рождения: {DateOfBirth.ToShortDateString()}"; 
        }
        public virtual string ToShortString()
        {
            return $"{Name}, {Surname}";
        }
    }
}
