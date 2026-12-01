using System;
using System.Collections.Generic;
using System.Text;

namespace ThisHomeWork.Probleme
{
    internal static class Problem25
    {
        public static void Run()
        {
            Console.WriteLine("Introduceti un numar pentru a afla numarul de cifre: ");
            int n = int.Parse(Console.ReadLine());
            int i = 0;
            int r = 0;


            while (n > 0)
            {
                i = n % 10;
                n = n / 10;
                r = r + 1;
            }

            Console.Write(r);
        }
    }
}
