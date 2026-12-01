using System;
class Program
{
    static void Main()
    {
        string n;
        Console.WriteLine("Introdu un text:");
        n = Console.ReadLine();

        Console.WriteLine("Ult caracter este: " + n[n.Length - 1]);
    }
}