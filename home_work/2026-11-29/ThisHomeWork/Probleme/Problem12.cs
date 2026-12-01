using System;
using System.Collections.Generic;
using System.Text;

namespace ThisHomeWork.Probleme
{
    internal static class Problem12
    {
        public static void Run()
        {
            Console.WriteLine("Introduceti un numar: ");

            int n = int.Parse(Console.ReadLine());

            if (n < 5)
            {
                Console.Write("Insuficient");
            }
            else if (n > 4 & n < 8)
            {
                Console.Write("Bine");
            }
            else
            {
                Console.Write("F bine");
            }
        }           
    }
}
