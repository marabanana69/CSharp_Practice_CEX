using System;
class Program
{
    static void Main()
    {
        double d, t = 0;
        Console.Write("d = ");
        d = int.Parse(Console.ReadLine());

        if (d == 5)
        {
            t = d * 3;
        }
        else if (d > 5 && d < 21)
        {
            t = d * 2.5;
        }
        else if (d > 20)
        {
            t = d * 2;
        }
        Console.Write(t);
        

    }
}
