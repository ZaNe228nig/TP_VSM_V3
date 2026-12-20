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
    }
}
