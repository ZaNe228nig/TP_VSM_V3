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
    }
}
