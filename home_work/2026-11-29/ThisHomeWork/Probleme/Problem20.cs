using System;
using System.Collections.Generic;
using System.Text;

namespace ThisHomeWork.Probleme
{
    internal static class Problem20
    {
        public static void Run()
        {
            Console.WriteLine("Introduceti un operator: ");
            char n = char.Parse(Console.ReadLine());

            switch (n)
            {
                case '+':
                    Console.Write("adunare");
                    break;
                case '-':
                    Console.Write("scadere");
                    break;
                case '*':
                    Console.Write("inmultire");
                    break;
                case '/':
                    Console.Write("impartire");
                    break;
            }
        }
    }
}
