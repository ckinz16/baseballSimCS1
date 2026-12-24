namespace baseballSimCS1
{
    internal class Count
    {
        public int balls;
        public int strikes;

        /// <summary>Returns true if this was strike three.</summary>
        public bool AddStrike()
        {
            strikes++;
            return strikes == 3;
        }

        /// <summary>Returns true if this was ball four.</summary>
        public bool AddBall()
        {
            balls++;
            return balls == 4;
        }

        /// <summary>A foul is a strike, except that it can't be strike three.</summary>
        public void AddFoul()
        {
            if (strikes < 2)
            {
                strikes++;
            }
        }

        public string GetCount()
        {
            return $"{balls}-{strikes}";
        }
    }
}
