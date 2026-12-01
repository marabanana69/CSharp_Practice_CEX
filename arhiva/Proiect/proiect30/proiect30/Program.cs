using System;
class Program
{
    static void Main()
    {
        int a;
        float b;
        Console.WriteLine("Introdu un nr: ");
        a = int.Parse(Console.ReadLine());

        Console.WriteLine("Introdu alt nr: ");
        b = float.Parse(Console.ReadLine());

        Console.WriteLine(a);
        Console.WriteLine(b);
    }
}
