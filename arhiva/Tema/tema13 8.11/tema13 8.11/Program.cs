using System;
class Program
{
    static void Main()
    {
        int a, b, s;

        Console.Write("a = ");
        a = int.Parse(Console.ReadLine());

        Console.Write("b = ");
        b = int.Parse(Console.ReadLine());

        if (a % 2 == b % 2)
        {
            s = a + b;
            Console.Write("s = " + s);
        }
        else
        {
            s = a * b;
            Console.Write("s = " + s);
        }
    }
}
