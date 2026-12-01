using System;
class Program 
{
    static void Main()
    {
        int n, a, b;

        Console.Write("n = ");
        n = int.Parse(Console.ReadLine());

        a = n / 100;
        b = n % 10;

        if (n >= 100 && n <= 999 && a == b)
        {
            Console.Write("Numar palindrom");
        }
    }
}

