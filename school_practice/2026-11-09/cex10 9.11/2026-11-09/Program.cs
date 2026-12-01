namespace Instructiuni
{
    class Program
    {
        static void Main()
        {
            int i = 0, n;

            Console.Write("n = ");
            n = int.Parse(Console.ReadLine());

            while (i < n)
            {
                Console.Write(i);
                i = i + 2;
            }
        }
    }

}
