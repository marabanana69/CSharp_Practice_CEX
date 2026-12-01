using System;
class Program
{
    static void Main()
    {
        double s, p;
        int v;

        Console.Write("s = ");
        s = double.Parse(Console.ReadLine());

        Console.Write("v = ");
        v = int.Parse(Console.ReadLine());

        if (s > 300 && v > 60)
            p = s - s * 20 / 100;
        else
            p = s - s * 5 / 100;

        Console.Write(p);
    }
}
