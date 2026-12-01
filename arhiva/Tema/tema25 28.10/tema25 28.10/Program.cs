using System;
class Program
{
    static void Main()
    {
        int a, b, c;
        Console.Write("a = ");
        a = int.Parse(Console.ReadLine());



        Console.WriteLine("b = ");
        b = int.Parse(Console.ReadLine());

        Console.Write("c = ");
        c = int.Parse(Console.ReadLine());

        if (a>b && a> c)
        {
            Console.Write(a);
        }
        else if (b > a && b > c)
        {
            Console.Write(b);
        }
        else
        {
            Console.Write(c);
        }
    }

}
