using System;
using System.Collections.Generic;
using System.Text;

namespace ThisHomeWork.Probleme
{
    internal static class Problem2
    {
        public static void Run()
        {
            Console.WriteLine("Introduceti varsta: ");
            int n = int.Parse(Console.ReadLine());

            if (n > 18 || n == 18)
            {
                Console.Write("Major");
            }
        }
    }
}
