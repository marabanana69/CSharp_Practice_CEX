using System;
using System.Collections.Generic;
using System.Text;

namespace ThisHomeWork.Probleme
{
    internal static class Problem36
    {
        public static void Run()
        { 

            Console.WriteLine("Introduceti un numar: ");
            int n = int.Parse(Console.ReadLine());
            int s = 0;

            int[] v = new int[n];

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("Introduceti elementul " + (i) + ": ");
                v[i] = int.Parse(Console.ReadLine());
            }

            foreach (int x in v)
            {
                s = s + x;
            }
            Console.WriteLine("Suma elementelor este: " + s);
        }   
    }
}
