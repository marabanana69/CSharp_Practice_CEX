using System;
using System.Collections.Generic;
using System.Text;

namespace ThisHomeWork.Probleme
{
    internal static class Problem19
    { 
        public static void Run()
        {
            Console.WriteLine("Introduceti nota reprezentata prin litera: ");
            char n = char.Parse(Console.ReadLine());

            switch (n)
            {
                case 'A':
                    Console.Write("Foarte bine");
                    break;
                case 'B':
                    Console.Write("Bine");
                    break;
                case 'C':
                    Console.Write("Nu prea bine");
                    break;
                case 'D':
                    Console.Write("Insuficient");
                    break;
            }
        }

    }
}
