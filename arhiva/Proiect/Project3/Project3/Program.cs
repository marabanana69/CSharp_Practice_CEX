using System;

class Program
{
    static void Main()
    {
        Console.Write("Primul text = ");
        string s1 = Console.ReadLine();

        Console.Write("Al doilea text = ");
        string s2 = Console.ReadLine();

        string rezultat = s1 + s2;

        Console.WriteLine("Textul concatenat = " + rezultat);
    }
}