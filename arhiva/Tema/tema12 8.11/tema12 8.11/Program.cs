using System;
class Program
{
    static void Main()
    {
        double s, c, t;

        Console.Write("s = ");
        s = double.Parse(Console.ReadLine());

        if (s % 100 == 0)
            c = s * 1 / 100;
        else
            c = 5;

        t = s + c;

        Console.Write("t = " + t);
    }
}
