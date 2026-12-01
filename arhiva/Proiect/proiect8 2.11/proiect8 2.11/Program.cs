using System;
class Program
{
    static void Main()
    {
        int nr;
        Console.Write("nr = ");
        nr = int.Parse(Console.ReadLine());

        if (nr % 2 == 0)
        {
            Console.Write("nr e par");
        }
        else
        {
            Console.Write("nr e impar");
        }
    }
}
