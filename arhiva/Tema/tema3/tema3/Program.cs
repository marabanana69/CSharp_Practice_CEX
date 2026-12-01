using System;
using System.Runtime.InteropServices.Marshalling;
class Program
{
    static void Main()
    {
        int a, b;
        Console.Write("a =");
        a = int.Parse(Console.ReadLine());

        Console.Write("b = ");
        b = int.Parse(Console.ReadLine());

        Console.Write("Media este " + ((a + b) / 2));
    }
}
