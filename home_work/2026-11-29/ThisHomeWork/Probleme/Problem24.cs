using System;
using System.Collections.Generic;
using System.Text;

namespace ThisHomeWork.Probleme
{
    internal static class Problem24
    {
        public static void Run()
        {
            Console.WriteLine("Introduceti un numar pana la care doriti sa se afiseze numerele pare: ");
            int n = int.Parse(Console.ReadLine());
            int i = 0;

            while (i < n)
            {
                Console.Write(i);
                i = i + 2;
            }
        }
    }
}
