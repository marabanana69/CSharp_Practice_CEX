using System;
class Program
{
    static void Main()
    {
        float a, b, c, d;
        Console.WriteLine("a = ");
        a = float.Parse(Console.ReadLine());

        Console.WriteLine("b = ");
        b = float.Parse(Console.ReadLine());

        Console.WriteLine("c = ");
        c = float.Parse(Console.ReadLine());

        Console.WriteLine("d = ");
        d = float.Parse(Console.ReadLine());

        float s = a + b + c + d;
        float v = s / 2;

        Console.WriteLine("Suma este " + s + " iar media este " + v);
    }
}