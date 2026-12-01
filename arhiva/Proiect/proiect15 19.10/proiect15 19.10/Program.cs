using System;
class Program
{
    static void Main()
    {
        int n, m;
        Console.Write("n =");
        n = int.Parse(Console.ReadLine());

        Console.Write("m =");
        m = int.Parse(Console.ReadLine());

        if (n > m)
        {
            Console.Write("N e mai mare decat m");
        }
        else
        {
            Console.Write("M este mai mare decat n");
        }
    }
}
