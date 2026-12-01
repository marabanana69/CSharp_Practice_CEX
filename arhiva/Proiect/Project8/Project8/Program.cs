using System;

class Program
{
    static void Main()
    {
        Console.Write("Primul numar real = ");
        float a = float.Parse(Console.ReadLine());

        Console.Write("Al doilea numar real = ");
        float b = float.Parse(Console.ReadLine());

        float rezultat = a / b;

        Console.WriteLine("Rezultatul impartirii este: " + rezultat);
    }
}
