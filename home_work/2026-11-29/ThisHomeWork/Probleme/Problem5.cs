using System;
using System.Collections.Generic;
using System.Text;

namespace ThisHomeWork.Probleme
{
    internal static class Problem5
    {
        public static void Run()
        {
            int n = int.Parse(Console.ReadLine());

            if (n > 5 || n == 5)
            {
                Console.Write("Admis");
            }
        }
    }
}
