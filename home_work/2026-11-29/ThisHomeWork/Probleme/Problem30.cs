using System;
using System.Collections.Generic;
using System.Text;

namespace ThisHomeWork.Probleme
{
    internal static class Problem30
    {
        public static void Run()
        { 
            Console.WriteLine("Introduceti un numar pentru a afla daca este prim: ");
            int n = int.Parse(Console.ReadLine());

            for (int i = 0; i < n; i++)
            {
                if (n % i != 0)
                {
                    Console.Write("prim");
                }
            }
        }
    }
}
