using System;
using System.Collections.Generic;
using System.Text;

namespace TeamProject
{
    internal class ResearchTeam
    {
        private string topic;
        private string organization;
        private int regNumber;
        private TimeFrame duration;
        private Paper[] papers;

        public ResearchTeam(string topic, string organization, int regNumber, TimeFrame duration)
        {
            this.topic = topic;
            this.organization = organization;
            this.regNumber = regNumber;
            this.duration = duration;
            this.papers = new Paper[0];
        }

        public ResearchTeam()
        {
            this.topic = "Тема не указана";
            this.organization = "Организация не указана";
            this.regNumber = 0;
            this.duration = default;
            this.papers = new Paper[0];
        }

        public string Topic
        {
            get { return topic; }
            set { topic = value; }
        }

        public string Organization
        {
            get { return organization; }
            set { organization = value; }
        }

        public int RegNumber
        {
            get { return regNumber; }
            set { regNumber = value; }
        }

        public TimeFrame Duration
        {
            get { return duration; }
            set { duration = value; }
        }

        public Paper[] Papers
        {
            get { return papers; }
            set { papers = value; }
        }
        public Paper LastPaper
        {
            get
            {
                if (papers.Length == 0)
                {
                    return null;
                }

                Paper last = papers[0];
                for (int i = 1; i < papers.Length; i++)
                {
                    if (papers[i].Date > last.Date)
                    {
                        last = papers[i];
                    }
                }
                return last;
            }
        }

        public bool this[TimeFrame value]
        {
            get { return duration == value; }
        }

        public void AddPapers(params Paper[] newPapers)
        {
            Paper[] result = new Paper[papers.Length + newPapers.Length];
            for (int i = 0; i < papers.Length; i++)
            {
                result[i] = papers[i];
            }
            for (int i = 0; i < newPapers.Length; i++)
            {
                result[papers.Length + i] = newPapers[i];
            }
            papers = result;
        }

        public override string ToString()
        {
            string result = "Тема: " + topic + ", организация: " + organization +
                            ", рег. номер: " + regNumber + ", продолжительность: " + duration + "\nПубликации:";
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
    }
}
