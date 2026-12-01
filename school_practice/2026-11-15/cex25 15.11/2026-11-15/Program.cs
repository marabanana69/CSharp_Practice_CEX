namespace Instructiuni
{
    class Program
    {
        static void Main()
        {
            int n = int.Parse(Console.ReadLine());
            for(int i = 0; i < n + 1; i++)
            {
                if (i % 3 == 0)
                {
                    Console.Write(i);
                }
            }
        }
    }
}
