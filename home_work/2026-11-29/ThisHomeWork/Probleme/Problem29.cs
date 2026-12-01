using System;
using System.Collections.Generic;
using System.Text;

namespace ThisHomeWork.Probleme
{
    internal static class Problem29
    {
        public static void Run()
        {
            Console.WriteLine("Introduceti un numar: ");
            int n = int.Parse(Console.ReadLine());
            int r = 0;

            for (int i = 0; i < n; i++)
            {
                if (n % i == 0)
                {
                    r = r + 1;
                }
            }
        }
    }
}
