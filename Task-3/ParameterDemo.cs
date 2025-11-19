namespace OOPTasks
{
    public class ParameterDemo
    {
        public void AddRef(ref int number)
        {
            number += 5;
        }

        public void GenerateName(out string person)
        {
            person = "Aayusha Nepali";
        }

        public int Combine(params int[] data)
        {
            int total = 0;
            foreach (var d in data) total += d;
            return total;
        }
    }
}
