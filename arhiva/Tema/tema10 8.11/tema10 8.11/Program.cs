using System;
class Program
{
    static void Main()
    {
        double n, p;

        Console.Write("n = ");
        n = double.Parse(Console.ReadLine());

        if (n <= 100)
            p = n * 0.8;
        else
            p = n * 1.2;

        Console.Write(p);
    }
}
