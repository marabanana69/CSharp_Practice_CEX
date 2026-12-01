using System;
class Program
{
    static void Main()
    {
        string nc, pr;
        Console.WriteLine("Introdu numele:");
        nc = Console.ReadLine();

        pr = nc.Substring(nc.IndexOf(' ') + 1);
        Console.Write("Prenumele este: " + pr);
    }
}