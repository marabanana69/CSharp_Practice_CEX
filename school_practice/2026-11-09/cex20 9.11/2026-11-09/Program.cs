namespace Instructiuni
{
    class Program
    {
        static void Main()
        {
            int n, i = 1;

            n = int.Parse(Console.ReadLine());

            for (i = 1; i < n; i = i + 2)
            {
                Console.Write(i);
            }
        }
    }
}
