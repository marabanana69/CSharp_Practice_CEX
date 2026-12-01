using System;
using System.Collections.Generic;
using System.Text;

namespace ThisHomeWork.Probleme
{
    internal static class Problem6
    {
        public static void Run()
        {
            Console.WriteLine("Introduceti nota: ");
            int n = int.Parse(Console.ReadLine());

            if (n > 5 || n == 5)
            {
                Console.Write("Admis");
            }
        }
    }
}
