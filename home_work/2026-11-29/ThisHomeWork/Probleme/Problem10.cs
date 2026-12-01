using System;
using System.Collections.Generic;
using System.Text;

namespace ThisHomeWork.Probleme
{
    internal static class Problem10
    {
        public static void Run()
        {
            Console.WriteLine("Introduceti nota: ");
            int n = int.Parse(Console.ReadLine());

            if (n > 5)
            {
                Console.Write("promovat");
            }
            else
            {
                Console.Write("nepromovat");
            }
        }

    }
}
