using System;
using System.Collections.Generic;
using System.Text;

namespace ThisHomeWork.Probleme
{
    internal static class Problem9
    {
        public static void Run()
        {
            Console.WriteLine("Introduceti un valoarea temperaturii: ");
            int n = int.Parse(Console.ReadLine());

            if (n > 0)
            {
                Console.Write("Cald");
            }
            else
            {
                Console.Write("Rece");
            }
        }   
    }
}
