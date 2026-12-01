using System;
using System.Collections.Generic;
using System.Text;

namespace ThisHomeWork.Probleme
{
    internal static class Problem31
    {
        public static void Run()
        {
            Console.WriteLine("Introduceti un numar: ");
            int n = int.Parse(Console.ReadLine());

            int[] v = new int[n];

            for (int i = 0; i < n; i++)
            {
                v[i] = int.Parse(Console.ReadLine());
            }

            for (int i = 0; i < n; i++)
            {
                Console.Write(v[i]);
            }
        }

    }
}
