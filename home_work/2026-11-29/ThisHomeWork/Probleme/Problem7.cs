using System;
using System.Collections.Generic;
using System.Text;

namespace ThisHomeWork.Probleme
{
    internal static class Problem7
    {
        public static void Run()
        {
            Console.WriteLine("Introduceti un numar: ");
            int n = int.Parse(Console.ReadLine());

            if (n % 2 == 0)
            {
                Console.Write("Par");
            }
            else
            {
                Console.Write("Impar");
            }
        }
    }
}
