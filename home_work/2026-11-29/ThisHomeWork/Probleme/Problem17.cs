using System;
using System.Collections.Generic;
using System.Text;

namespace ThisHomeWork.Probleme
{
     internal static class Problem17
    {
        public static void Run()
        {
            Console.WriteLine("Introduceti numarul corespunzator zilei saptamanii: ");
            int n = int.Parse(Console.ReadLine());

            switch (n)
            {
                case 1:
                    Console.Write("luni");
                    break;
                case 2:
                    Console.Write("marti");
                    break;
                case 3:
                    Console.Write("miercuri");
                    break;
                case 4:
                    Console.Write("joi");
                    break;
                case 5:
                    Console.Write("vineri");
                    break;
                case 6:
                    Console.Write("Sambata");
                    break;
                case 7:
                    Console.Write("Duminica");
                    break;
                default:
                    Console.Write("Nu exista aceasta zi a saptamanii");
                    break;
            }

        }


    }
}
