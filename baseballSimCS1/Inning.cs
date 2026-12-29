namespace baseballSimCS1
{
    internal class Inning
    {
        public int Outs { get; private set; }

        public void AddOuts(int count)
        {
            Outs += count;
        }
    }
}
