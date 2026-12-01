using System;
using System.Collections.Generic;
using System.Text;

namespace ThisHomeWork.Probleme
{
    internal static class Problem28
    {
        public static void Run()
        {
            Console.WriteLine("Introduceti un numar pentru a afla tabla inmultirii: ");
            int n = int.Parse(Console.ReadLine());

            for (int i = 0; i <= 10; i++)
            {
                Console.Write(i * n);
            }
        }
    }
}
