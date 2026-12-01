using System;
class Program
{
    static void Main()
    {
        int a, b, c;
        Console.WriteLine("a = ");
        a = int.Parse(Console.ReadLine());

        Console.WriteLine("b = ");
        b = int.Parse(Console.ReadLine());

        Console.Write("c = ");
        c = int.Parse(Console.ReadLine());

        if (a > b && a > c)
        {
            Console.WriteLine("a e cel mai mare nr");
        }
        else if (b > a && b > c)
        {
            Console.WriteLine("b e cel mai mare nr");
        }
        else
        {
            Console.WriteLine("c e cel mai mare nrr");
        }
    }
}
