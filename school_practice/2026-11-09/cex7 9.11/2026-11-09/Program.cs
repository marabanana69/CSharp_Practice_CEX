namespace Instructiuni
{
    class Program
    {
        static void Main()
        {
            int n, i = 0, s = 0;

            Console.Write("n = ");
            n = int.Parse(Console.ReadLine());

            while (i < n)
            {
               if (n % 2 == 0)
                {
                    s = s + i;
                    i++;
                }
            }
            Console.Write(i);
        }
    }
}
