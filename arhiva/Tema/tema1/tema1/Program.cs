using System;
class Program
{
    static void Main()
    {
        int a, b;
        Console.WriteLine("Introdu un nr.");
        a = int.Parse(Console.ReadLine());

        Console.WriteLine("Introdu alt nr.");
        b = int.Parse(Console.ReadLine());

        Console.WriteLine("Produsul este" + (a * b));
    }
}
