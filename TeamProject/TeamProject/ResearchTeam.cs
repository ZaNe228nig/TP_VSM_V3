using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace TeamProject
{
    internal class ResearchTeam : Team, INameAndCopy, IEnumerable
    {
        private string topic;
        private TimeFrame duration;
        private ArrayList members;
        private ArrayList papers;

        public ResearchTeam(string topic, string organization, int regNumber, TimeFrame duration)
            : base(organization, regNumber)
        {
            this.topic = topic;
            this.duration = duration;
            members = new ArrayList();
            papers = new ArrayList();
        }

        public ResearchTeam() : base()
        {
            topic = "Тема не указана";
            duration = TimeFrame.Year;
            members = new ArrayList();
            papers = new ArrayList();
        }

        public string Topic
        {
            get { return topic; }
            set { topic = value; }
        }

        public TimeFrame Duration
        {
            get { return duration; }
            set { duration = value; }
        }

        public ArrayList Papers
        {
            get { return papers; }
            set { papers = value; }
        }

        public ArrayList Members
        {
            get { return members; }
            set { members = value; }
        }

        public Paper LastPaper
        {
            get
            {
                if (papers.Count == 0)
                {
                    return null;
                }

                Paper last = (Paper)papers[0];
                for (int i = 1; i < papers.Count; i++)
                {
                    Paper current = (Paper)papers[i];
                    if (current.Date > last.Date)
                    {
                        last = current;
                    }
                }
                return last;
            }
        }

        public Team TeamInfo
        {
            get { return new Team(organization, regNumber); }
            set
            {
                organization = value.Organization;
                regNumber = value.RegNumber;
            }
        }

        public bool this[TimeFrame value]
        {
            get { return duration == value; }
        }

        public void AddPapers(params Paper[] newPapers)
        {
            for (int i = 0; i < newPapers.Length; i++)
            {
                papers.Add(newPapers[i]);
            }
        }

        public void AddMembers(params Person[] newMembers)
        {
            for (int i = 0; i < newMembers.Length; i++)
            {
                members.Add(newMembers[i]);
            }
        }

        public override object DeepCopy()
        {
            ResearchTeam copy = new ResearchTeam(topic, organization, regNumber, duration);
            foreach (Person member in members)
            {
                copy.members.Add(member.DeepCopy());
            }
            foreach (Paper paper in papers)
            {
                copy.papers.Add(paper.DeepCopy());
            }
            return copy;
        }

        public override string ToString()
        {
            string result = "Тема: " + topic + ", организация: " + organization +
                            ", рег. номер: " + regNumber + ", продолжительность: " + duration + "\nПубликации:";
            result += "\nУчастники:";
            foreach (Person member in members)
            {
                result += "\n" + member.ToString();
            }
            result += "\nПубликации:";
            foreach (Paper p in papers)
            {
                result += "\n" + p.ToString();
            }
            return result;
        }

        public virtual string ToShortString()
        {
            return "Тема: " + topic + ", организация: " + organization +
                   ", рег. номер: " + regNumber + ", продолжительность: " + duration;
        }

        public IEnumerator GetEnumerator()
        {
            return new ResearchTeamEnumerator(members, papers);
        }

        public IEnumerable MembersWithoutPapers()
        {
            foreach (Person member in members)
            {
                bool hasPaper = false;
                foreach (Paper paper in papers)
                {
                    if (paper.Author == member)
                    {
                        hasPaper = true;
                    }
                }
                if (!hasPaper)
                {
                    yield return member;
                }
            }
        }

        public IEnumerable PapersLastYears(int n)
        {
            foreach (Paper paper in papers)
            {
                if (paper.Date >= DateTime.Now.AddYears(-n))
                {
                    yield return paper;
                }
            }
        }

        public IEnumerable MembersWithManyPapers()
        {
            foreach (Person member in members)
            {
                int count = 0;
                foreach (Paper paper in papers)
                {
                    if (paper.Author == member)
                    {
                        count++;
                    }
                }
                if (count > 1)
                {
                    yield return member;
                }
            }
        }

        public IEnumerable PapersLastYear()
        {
            foreach (Paper paper in papers)
            {
                if (paper.Date >= DateTime.Now.AddYears(-1))
                {
                    yield return paper;
                }
            }
        }
    }
}
