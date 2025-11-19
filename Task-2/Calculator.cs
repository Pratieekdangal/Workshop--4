namespace OOPTasks
{
    public class Calculator
    {
        public void Intro()
        {
            Console.WriteLine("Using Calculator");
        }

        public int Sum(int a, int b)
        {
            return a + b;
        }

        public int Multiply(int x, int y = 2)
        {
            return x * y;
        }
    }
}
