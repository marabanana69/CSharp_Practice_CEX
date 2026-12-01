using System;
using System.Collections.Generic;
using System.Text;

namespace ThisHomeWork.Probleme
{
    internal static class Problem23
    {
        public static void Run()
        {
            Console.WriteLine("Introduceti un numar pana la care doriti sa se afiseze suma numerelor: ");
            int n = int.Parse(Console.ReadLine());
            int i = 0;
            int s = 0;

            while (i < n)
            {
                s = s + i;
                i++;
            }
            Console.Write(s);
        }

    }
}
