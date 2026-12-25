using System;
using System.Collections.Generic;
using System.Text;

namespace TeamProject
{
    class Team : INameAndCopy
    {
        protected string organization;
        protected int regNumber;

        public Team(string organization, int regNumber)
        {
            this.organization = organization;
            this.regNumber = regNumber;
        }

        public Team()
        {
            organization = "Организация не указана";
            regNumber = 1;
        }

        public string Organization
        {
            get { return organization; }
            set { organization = value; }
        }

        public int RegNumber
        {
            get { return regNumber; }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("Регистрационный номер должен быть больше 0");
                }
                regNumber = value;
            }
        }

        public string Name
        {
            get { return organization; }
            set { organization = value; }
        }

        public virtual object DeepCopy()
        {
            return new Team(organization, regNumber);
        }

        public override bool Equals(object obj)
        {
            if (obj == null || obj.GetType() != this.GetType())
            {
                return false;
            }
            Team other = (Team)obj;
            return organization == other.organization && regNumber == other.regNumber;
        }

        public static bool operator ==(Team a, Team b)
        {
            if (ReferenceEquals(a, null))
            {
                return ReferenceEquals(b, null);
            }
            return a.Equals(b);
        }

        public static bool operator !=(Team a, Team b)
        {
            return !(a == b);
        }

        public override int GetHashCode()
        {
            int hash = 17;
            hash = hash * 31 + organization.GetHashCode();
            hash = hash * 31 + regNumber;
            return hash;
        }

        public override string ToString()
        {
            return "Организация: " + organization + ", рег. номер: " + regNumber;
        }
    }
}