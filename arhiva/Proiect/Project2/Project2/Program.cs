using System;
class Program
{
    static void Main()
    {
        int a, b;
        Console.Write("a = ");
        a = int.Parse(Console.ReadLine());
        Console.Write("b = ");
        b = int.Parse(Console.ReadLine());

        Console.WriteLine("Suma = " + (a + b));
        Console.WriteLine("Diferenta = " + (a - b));
        Console.WriteLine("Produs = " + (a * b));
        Console.WriteLine("Cat = " + (a / b));
    }
}