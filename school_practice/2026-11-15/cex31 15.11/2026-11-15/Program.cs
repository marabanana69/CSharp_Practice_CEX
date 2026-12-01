namespace Instructiuni
{
    class Program
    {
        static void Main()
        {
            int n = int.Parse(Console.ReadLine());
            int[] vec = new int[n];

            for (int i = 0; i < n; i++)
            {
                vec[i] = int.Parse(Console.ReadLine());
            }

            for (int i = 0; i < n; i++)
            {
                Console.Write(vec[i] + " ");
            }
        }
    }
}
