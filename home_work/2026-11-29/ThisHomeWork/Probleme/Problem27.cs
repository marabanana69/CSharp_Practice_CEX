using System;
using System.Collections.Generic;
using System.Text;

namespace ThisHomeWork.Probleme
{
    internal static class Problem27
    {
        public static void Run()
        {
            Console.WriteLine("Introduceti un numar pentru a afla factorialul: ");
            int n = int.Parse(Console.ReadLine());
            int p = 1;

            for (int i = n; i >= 1; i--)
            {
                p = p * i;
            }
            Console.Write(p);
        }
    }
}
