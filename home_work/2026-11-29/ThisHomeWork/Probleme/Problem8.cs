using System;
using System.Collections.Generic;
using System.Text;

namespace ThisHomeWork.Probleme
{
    internal static class Problem8
    {
        public static void Run()
        {
            Console.WriteLine("Introduceti un numar: ");
            int n = int.Parse(Console.ReadLine());

            if (n > 0)
            {
                Console.Write("Pozitiv");
            }
            else
            {
                Console.Write("Negativ");
            }
        }
    }
}