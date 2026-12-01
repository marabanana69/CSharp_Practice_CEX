using System;
class Program
{
    static void Main()
    {
        int a, b, c;
        Console.Write("a = ");
        a = int.Parse(Consle.ReadLine());
        Console.Write("b = ");
        b = int.Parse(Console.ReadLine());
        Console.Write("c = ");
        c = int.Parse(Console.ReadLine());

        if (a > b && a > c)
        {
            Console.Write("a e cel mai mare");
        }
        else if (b > a && b > c)
        {
            Console.Write("b e cel mai mare");
        }
        else if (c > a && c > b)
        {
            Console.Write("c e cel mai mare");
        }
    }
}
