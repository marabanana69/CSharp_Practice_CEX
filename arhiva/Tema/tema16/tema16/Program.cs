using System;
class Program
{
    static void Main()
    {
        int a;
        float b;
        Console.WriteLine("Scrie un nr de tip int:");
        a = int.Parse(Console.ReadLine());

        Console.WriteLine("Scrie un nr de tip float:");
        b = float.Parse(Console.ReadLine());
        Console.WriteLine("Suma celor doua numere este: " + (a + b));
    }
}       
