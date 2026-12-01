using System;
using System.Collections.Generic;
using System.Text;

namespace ThisHomeWork.Probleme
{
     internal static class Problem18
    {
        public static void Run()
        {
            Console.WriteLine("Introduceti un numarul lunii calendaristice: ");
            int n = int.Parse(Console.ReadLine());

            switch (n)
            {
                case 1:
                    Console.Write("Este iarna");
                    break;
                case 2:
                    Console.Write("Este iarna");
                    break;
                case 3:
                    Console.Write("Este primavara");
                    break;
                case 4:
                    Console.Write("Este primavara");
                    break;
                case 5:
                    Console.Write("Este primavara");
                    break;
                case 6:
                    Console.Write("Este vara");
                    break;
                case 7:
                    Console.Write("Este vara");
                    break;
                case 8:
                    Console.Write("Este vara");
                    break;
                case 9:
                    Console.Write("Este toamna");
                    break;
                case 10:
                    Console.Write("Este toamna");
                    break;
                case 11:
                    Console.Write("Este toamna");
                    break;
                case 12:
                    Console.Write("Este iarna");
                    break;
                default:
                    Console.Write("Nu exista aceasta luna");
                    break;
            }
        }
    }
}
