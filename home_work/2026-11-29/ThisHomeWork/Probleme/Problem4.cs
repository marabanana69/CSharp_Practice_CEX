using System;
using System.Collections.Generic;
using System.Text;

namespace ThisHomeWork.Probleme
{
    internal static class Problem4
    { 
        public static void Run()
        {

            char n = char.Parse(Console.ReadLine());

            if (char.IsUpper(n))
            {
                Console.Write("litera mare");
            }
        }
    }
}
