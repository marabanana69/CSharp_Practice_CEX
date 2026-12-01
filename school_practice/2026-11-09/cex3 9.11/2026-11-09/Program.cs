namespace Instructiuni
{
    class Program
    {
        static void Main()
        {
            int n, i = 0;
            Console.Write("n = ");
            n = int.Parse(Console.ReadLine());

            while (n > 0)
            {
                Console.Write("n = " + n);
                n--;
            }
        }
    }
}
