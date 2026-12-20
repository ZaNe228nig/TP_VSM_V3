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
                if (papers == null || papers.Length == 0)
                {
                    return null;
                }

                Paper latest = papers[0];
                for (int i = 1; i < papers.Length; i++)
                {
                    if (papers[i].Date > latest.Date)
                    {
                        latest = papers[i];
                    }
                }
                return latest;
            }
        }

        public bool this[TimeFrame value]
        {
            get
            {
                return duration == value;
            }
        }

        public void AddPapers(params Paper[] newPapers)
        {
            if (newPapers == null || newPapers.Length == 0)
            {
                return;
            }

            int oldLength = papers.Length;
            Paper[] updatedPapers = new Paper[oldLength + newPapers.Length];

            for (int i = 0; i < oldLength; i++)
            {
                updatedPapers[i] = papers[i];
            }

            for (int i = 0; i < newPapers.Length; i++)
            {
                updatedPapers[oldLength + i] = newPapers[i];
            }

            papers = updatedPapers;
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"Тема: {topic}");
            sb.AppendLine($"Организация: {organization}");
            sb.AppendLine($"Регистрационный номер: {regNumber}");
            sb.AppendLine($"Продолжительность: {duration}");
            sb.AppendLine("Публикации:");

            if (papers == null || papers.Length == 0)
            {
                sb.AppendLine("  Публикаций нет");
            }
            else
            {
                for (int i = 0; i < papers.Length; i++)
                {
                    sb.AppendLine($"  {papers[i].ToString()}");
                }
            }

            return sb.ToString();
        }

        public virtual string ToShortString()
        {
            return $"Тема: {topic}, Организация: {organization}, Рег. номер: {regNumber}, Продолжительность: {duration}";
        }
    }
}
