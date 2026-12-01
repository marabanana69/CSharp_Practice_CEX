using System;
class Program
{
    static void Main()
    {
        int n, b;
        double p = 0, t;
        Console.Write("n = ");
        n = int.Parse(Console.ReadLine());
        Console.Write("b = ");
        b = int.Parse(Console.ReadLine());

        switch (n)
        {
            case 1:
                p = 50;
                break;

            case 2:
                p = 25;
                break;

            case 3:
                p = 30;
                break;

            case 4:
                p = 35;
                break;
        }

        t = p * b;

        if (b >= 5)
            t = t * 10 / 100;

        Console.WriteLine(t);
    }
}