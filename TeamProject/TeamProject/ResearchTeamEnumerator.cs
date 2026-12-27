using System;
using System.Collections;

namespace TeamProject
{
    class ResearchTeamEnumerator : IEnumerator
    {
        private ArrayList members;
        private ArrayList papers;
        private int position = -1;

        public ResearchTeamEnumerator(ArrayList members, ArrayList papers)
        {
            this.members = members;
            this.papers = papers;
        }

        public object Current
        {
            get { return members[position]; }
        }

        public bool MoveNext()
        {
            position++;
            while (position < members.Count)
            {
                if (HasPaper((Person)members[position]))
                {
                    return true;
                }
                position++;
            }
            return false;
        }

        public void Reset()
        {
            position = -1;
        }

        private bool HasPaper(Person member)
        {
            foreach (Paper paper in papers)
            {
                if (paper.Author == member)
                {
                    return true;
                }
            }
            return false;
        }
    }
}