using System;
class Program
{
    static void Main()
    {
        int v, c;
        string n, p;
        Console.WriteLine("Introdu numele");
        n = Console.ReadLine();

        Console.WriteLine("Introdu prenumele");
        p = Console.ReadLine();

        Console.WriteLine("Introdu varsta");
        v = int.Parse(Console.ReadLine());

        Console.WriteLine("Introdu clasa");
        c = int.Parse(Console.ReadLine());

        Console.WriteLine(n);
        Console.WriteLine(p);
        Console.WriteLine(v);
        Console.WriteLine(c);
    }
}