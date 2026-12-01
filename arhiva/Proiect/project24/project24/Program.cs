using System;
class Program
{
    static void Main()
    {
        float a, b;
        Console.WriteLine("Introdu un nr:");
        a = float.Parse(Console.ReadLine());


        Console.WriteLine("Introdu alt nr:");
        b = float.Parse(Console.ReadLine());

        Console.WriteLine("Produsul este:" + (a * b));
    }
}
