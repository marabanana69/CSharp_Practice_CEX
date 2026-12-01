using System;
class Program
{
    static void Main()
    {
        int a, b;
        Console.WriteLine("Scrie un nr.");
        a = int.Parse(Console.ReadLine());

        Console.WriteLine("Scrie alt nr.");
        b = int.Parse(Console.ReadLine());

        Console.WriteLine("Restul impartirii este: " + (a % b));
    }
}
