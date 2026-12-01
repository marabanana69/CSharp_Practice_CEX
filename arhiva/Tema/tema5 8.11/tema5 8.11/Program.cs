using System;
class Program
{
    static void Main()
    {
        int n, a, b;

        Console.Write("n = ");
        n = int.Parse(Console.ReadLine());

        a = n / 10;
        b = n % 10;

        if (a + b == a * b)
        {
            Console.Write("nr special");
        }
    }
}
