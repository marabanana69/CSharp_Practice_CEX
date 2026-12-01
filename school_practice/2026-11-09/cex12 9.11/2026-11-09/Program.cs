namespace Instructiuni
{
    class Program
    {
        static void Main()
        {
            int n, i = 0, r = 0;

            Console.Write("N = ");
            n = int.Parse(Console.ReadLine());

            while(i < n + 1)
            {
                r = r + 1;

            }
            Console.Write(r);
        }
    }
}
