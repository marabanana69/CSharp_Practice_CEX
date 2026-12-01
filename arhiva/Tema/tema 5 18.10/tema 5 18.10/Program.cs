using System;
class Project
{
    static void Main()
    {
        string n, j;
        int v;
        Console.WriteLine("Introdu numele:");
        n = Console.ReadLine();

        Console.WriteLine("Introdu varsta:");
        v = int.Parse(Console.ReadLine());

        Console.WriteLine("Introdu judetul:");
        j = Console.ReadLine();

        Console.WriteLine("Numele este: " + n);
        Console.WriteLine("Varsta este: " + v);
        Console.WriteLine("Judetul este: " + j);
    }
}
