using System;
class Program
{
    static void Main()
    {
        double v, p;

        Console.Write("v = ");
        v = double.Parse(Console.ReadLine());

        if (v < 2000)
            p = 0;
        else if (v <= 5000)
            p = v * 5 / 100;
        else if (v <= 8000)
            p = v * 10 / 100;
        else
            p = v * 15 / 100;

        Console.Write(p);
    }
}
