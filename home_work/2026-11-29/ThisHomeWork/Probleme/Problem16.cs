using System;
using System.Collections.Generic;
using System.Text;

namespace ThisHomeWork.Probleme
{
    internal static class Problem16
    {
        public static void Run()
        {
            Console.WriteLine("Introduceti varsta: ");
            int n = int.Parse(Console.ReadLine());

            if (n > 4 & n < 13)
            {
                Console.Write("copil");
            }
            else if (n > 12 & n < 18)
            {
                Console.Write("adolescent");
            }
            else
            {
                Console.Write("adult");
            }
        }   
    }
}
