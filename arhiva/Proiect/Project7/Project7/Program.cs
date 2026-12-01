using System;
using System.Threading.Channels;

class Program
{
    static void Main()
    {
        Console.Write("Primul numar real = ");
        float x = float.Parse(Console.ReadLine());

        Console.Write("Al doilea numar real = ");
        float y = float.Parse(Console.ReadLine());

        float suma = x + y;

        Console.WriteLine("Suma numerelor reale este: " + suma);
    }
}
