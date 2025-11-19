namespace OOPTasks
{
    public class Player
    {
        public string Alias;
        public int Experience;
        public int Energy;

        public Player()
        {
            Console.WriteLine("Default player created");
            Alias = "Guest";
            Experience = 0;
            Energy = 0;
        }

        public Player(string a, int e, int n)
        {
            Alias = a;
            Experience = e;
            Energy = n;
        }
    }
}
