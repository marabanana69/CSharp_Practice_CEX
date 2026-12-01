using System;
class Program
{
    static void Main()
    {
        int varsta;
        string nume;

        Console.WriteLine("Introdu numele:");
        nume = Console.ReadLine();

        Console.WriteLine("Introdu varsta:");
        varsta = int.Parse(Console.ReadLine());

        Console.WriteLine("Numele introdus este " + nume);
        Console.WriteLine("Varsta introdusa este " + varsta);
    }
}

