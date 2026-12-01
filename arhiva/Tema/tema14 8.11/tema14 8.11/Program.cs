using System;
class Program
{
    static void Main()
    {
        double n, p;

        Console.Write("n = ");
        n = double.Parse(Console.ReadLine());

        if (n <= 3)
            p = n * 5;
        else
            p = n * 4 + 3;

        Console.Write(p);
    }
}