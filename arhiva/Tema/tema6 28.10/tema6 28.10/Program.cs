using System;
using System.Runtime.InteropServices.Marshalling;
class Program
{
    static void Main()
    {
        int n;
        Console.Write("n = ");
        n = int.Parse(Console.ReadLine());

        if (n % 10 == 0)
        {
            Console.Write("Multiplu de 10");
        }
    }

}