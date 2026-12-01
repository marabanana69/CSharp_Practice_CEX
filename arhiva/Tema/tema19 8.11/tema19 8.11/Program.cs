using System;
class Program
{
    static void Main()
    {
        double a, b, c;
        Console.Write("a = ");
        a = int.Parse(Console.ReadLine());

        Console.Write("b = ");
        b = int.Parse(Console.ReadLine());

        Console.Write("c = ");
        c = int.Parse(Console.ReadLine());

        if (a + b + c == 180)
        {
            if (a < 90 || b < 90 || c < 90)
            {
                Console.Write("ascutitunghic");
            }
            else if (a > 90 || b > 90 || c > 90)
            {
                Console.Write("obtuzunghic");
            }
            else if (a == 90 || b == 90 || c == 90)
            {
                Console.Write("dreptunghic");
            }
        }
        else
        {
            Console.Write("ung invalide");
        }
    }
}
