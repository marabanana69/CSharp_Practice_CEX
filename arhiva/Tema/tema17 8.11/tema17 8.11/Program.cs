using System;
class Program
{
    static void Main()
    {
        int n, a, b, c;

        Console.Write("n = ");
        n = int.Parse(Console.ReadLine());

        a = n / 100;
        b = n / 10 % 10;
        c = n % 10;

        if (a < b && b < c)
            Console.Write("crescatoare");
        else if (a > b && b > c)
            Console.Write("descrescatoare");
        else
            Console.Write("niciuna");
    }
}
