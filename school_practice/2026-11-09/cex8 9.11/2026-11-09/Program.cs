using System.Security.Cryptography;

namespace Instructiuni
{
    class Program
    {
        static void Main()
        {
            int n, s = 0, i = 0;

            Console.Write("n = ");
            n = int.Parse(Console.ReadLine());

            while (i < n)
            {
                if (i % 2 != 0)
                {
                    s = s + i;
                    i++;
                }
            }
        }
    }
}
