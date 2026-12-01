using System;
using System.Collections.Generic;
using System.Text;

namespace ThisHomeWork.Probleme
{
    internal static class Problem11
    {
        public static void Run()
        {
            Console.WriteLine("Introduceti un numar: ");
            int n = int.Parse(Console.ReadLine());

            if (n % 10 == 0)
            {
                Console.Write("multiplu de 10");
            }
            else
            {
                Console.Write("nu e multiplu de 10");
            }
        }
    }

}



