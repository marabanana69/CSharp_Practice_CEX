using System;
using System.Collections.Generic;
using System.Text;

namespace ThisHomeWork.Probleme
{
    internal static class Problem26
    {
        public static void Run()
        {
            Console.WriteLine("Introduceti un numar pana la care doriti sa se afiseze numerele descrescator: ");
            int n = int.Parse(Console.ReadLine());

            for (int i = n; i >= 1; i--)
            {
                Console.Write(i);
            }
        }
    }
}