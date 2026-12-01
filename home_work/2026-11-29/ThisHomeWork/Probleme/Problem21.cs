using System;
using System.Collections.Generic;
using System.Text;

namespace ThisHomeWork.Probleme
{
     internal static class Problem21
    {
        public static void Run()
        {
            Console.WriteLine("Introduceti un numar: ");
            int n = int.Parse(Console.ReadLine());

            switch (n)
            {
                case 1:
                    Console.Write("unu");
                    break;
                case 2:
                    Console.Write("doi");
                    break;
                case 3:
                    Console.Write("trei");
                    break;
                case 4:
                    Console.Write("patru");
                    break;
                case 5:
                    Console.Write("cinci");
                    break;
                case 6:
                    Console.Write("sase");
                    break;
                case 7:
                    Console.Write("sapte");
                    break;
                case 8:
                    Console.Write("opt");
                    break;
                case 9:
                    Console.Write("noua");
                    break;
                case 0:
                    Console.Write("zero");
                    break;
            }
        }
    }
}
