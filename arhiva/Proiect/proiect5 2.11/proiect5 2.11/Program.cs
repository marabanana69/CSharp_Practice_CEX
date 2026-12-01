using System;
class Program
{
    static void Main()
    {
        int a, b;
        Console.Write("a = ");
        a = int.Parse(Console.ReadLine());
        Console.Write("b = ");
        b = int.Parse(Console.ReadLine());

        if (a > b)
        {
            Console.Write(a);
        }
        else
        {
            Console.Write(b);
        }
    }
}

