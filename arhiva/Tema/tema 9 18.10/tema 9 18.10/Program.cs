using System;
class Program
{
    static void Main()
    {
        int a, b;
        Console.WriteLine("a = ");
        a = int.Parse(Console.ReadLine());

        Console.WriteLine("b = ");
        b = int.Parse(Console.ReadLine());

        if (a >= b)
        {
            Console.WriteLine("1.A");
        }
        else
        {
            Console.WriteLine("1.F");
        }
        if (a <= b)
        {
            Console.WriteLine("2.A");
        }
        else
        {
            Console.WriteLine("2.F");
        }

        if (a == b)
        {
            Console.WriteLine("3.A");
        }
        else
        {
            Console.WriteLine("3.F");
        }
        if (a != b)
        {
            Console.WriteLine("4.A");
        }
        else
        {
            Console.WriteLine("4.F");
        }
    }
}
