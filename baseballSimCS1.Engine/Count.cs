namespace baseballSimCS1
{
    internal class Count
    {
        public int Balls { get; private set; }
        public int Strikes { get; private set; }

        /// <summary>Returns true if this was strike three.</summary>
        public bool AddStrike()
        {
            Strikes++;
            return Strikes == 3;
        }

        /// <summary>Returns true if this was ball four.</summary>
        public bool AddBall()
        {
            Balls++;
            return Balls == 4;
        }

        /// <summary>A foul is a strike, except that it can't be strike three.</summary>
        public void AddFoul()
        {
            if (Strikes < 2)
            {
                Strikes++;
            }
        }
    }
}
