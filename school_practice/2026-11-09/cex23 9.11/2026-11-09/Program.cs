using System.Diagnostics.CodeAnalysis;

namespace Instructiuni
{
    class Program

    {
        static void Main() {
            int n = int.Parse(Console.ReadLine());
            int suma = 0;

            for (int i = 0; i < n; i++)
            {
                if (i % 2 != 0)
                {
                    suma = suma + i;
                }

            }
            Console.Write(suma);

        }
    
    }
}
