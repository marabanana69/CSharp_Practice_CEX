using System;
using System.Collections.Generic;
using System.Text;

namespace ThisHomeWork.Probleme
{
    internal static class Problem14
    {
        public static void Run()
        {
           Console.WriteLine("Introduceti un numar: ");
           int n = int.Parse(Console.ReadLine());

            if (n < 9)
            {
                Console.Write("Inghet");
            }
            else if (n > 9 & n < 30)
            {
                Console.Write("Bine");
            }
            else
            {
                Console.Write("Canicula");
            }
        }       
    }
}
