namespace Instructiuni
{
    class Program
    {
        static void Main()
        {
            int i = 0, n;

            n = int.Parse(Console.ReadLine());
            for (i = 0; i < n; i= i + 2)
            {
                Console.Write(i);
            }
        }
    }
}
