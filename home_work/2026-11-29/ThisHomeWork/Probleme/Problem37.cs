using System;
using System.Collections.Generic;
using System.Text;

namespace ThisHomeWork.Probleme
{
     internal static class Problem37
    {
        public static void Run()
        {
            Console.WriteLine("Introduceti un numar: ");
            int n = int.Parse(Console.ReadLine());

            Console.WriteLine("Introduceti un numar de comparat: ");   
            int val = int.Parse(Console.ReadLine());


            int[] v = new int[n];

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("Introduceti elementul " + (i) + ": ");
                v[i] = int.Parse(Console.ReadLine());
            }

            foreach (int x in v)
            {
                if (x > val)
                {
                    Console.Write(x);
                }
            }
        }
    }
}
