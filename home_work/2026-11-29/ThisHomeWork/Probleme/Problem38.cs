using System;
using System.Collections.Generic;
using System.Text;

namespace ThisHomeWork.Probleme
{
    internal static class Problem38
    {
        public static void Run()
        { 
            Console.WriteLine("Introduceti un numar: ");
            int n = int.Parse(Console.ReadLine());
            int r = 0;

            int[] v = new int[n];

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("Introduceti elementul " + (i) + ": ");
                v[i] = int.Parse(Console.ReadLine());
            }

            foreach (int x in v)
            {
                if (x < 0)
                {
                    r++;
                }
            }

            Console.WriteLine("Numarul de elemente negative este: " + r);
        }

    }
}
