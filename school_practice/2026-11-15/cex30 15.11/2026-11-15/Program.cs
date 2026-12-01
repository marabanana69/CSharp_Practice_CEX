namespace Instructiuni
{
    class Program
    { 
        static void Main()
        {
            int n = int.Parse(Console.ReadLine());

            for (int i = 0; i < n; i++)
            {
                if (i % 2 == 0)
                {
                    Console.Write(i);
                }
            }
        }
    }

}
