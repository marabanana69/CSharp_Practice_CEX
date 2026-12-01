using System;
class Program
{
    static void Main()
    {
        int a, b, c;

        Console.Write("a = ");
        a = int.Parse(Console.ReadLine());

        Console.Write("b = ");
        b = int.Parse(Console.ReadLine());

        Console.Write("c = ");
        c = int.Parse(Console.ReadLine());

        if (a > 0 && b > 0 && c > 0)
        {
            if (a * a + b * b == c * c || a * a + c * c == b * b || b * b + c * c == a * a)


            {
                Console.Write("Triunghi dreptunghic");
            }
        }
    }
}