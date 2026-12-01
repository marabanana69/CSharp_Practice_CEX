using System;
class Program
{
    static void Main()
    {
        double v, d;

        Console.Write("v = ");
        v = double.Parse(Console.ReadLine());

        Console.Write("d = ");
        d = double.Parse(Console.ReadLine());

        if (v > 200 && d < 10)
        {
            Console.Write("Transport gratuit");
        }
    }
}
