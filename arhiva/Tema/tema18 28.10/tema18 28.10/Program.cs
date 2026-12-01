using System;
class Program
{
    static void Main()
    {
        int a;
        Console.Write("a = ");
        a = int.Parse(Console.ReadLine());

        if (a % 3 == 0)
        {
            Console.Write("Nr e divizibil cu 3");
        }
        else
        {
            Console.Write("Nr nu e divizibil cu 3");
        }
    }
}
