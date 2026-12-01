using System;

class Program
{
    static void Main()
    {
        char c;
        Console.WriteLine("Scrie un caracter");
        c = char.Parse(Console.ReadLine());

        Console.WriteLine((int)c);
    }
}
