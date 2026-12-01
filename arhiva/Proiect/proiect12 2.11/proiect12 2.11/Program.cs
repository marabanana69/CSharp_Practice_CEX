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
            Console.Write("nr e divizibil cu 3");
        }
        else
        {
            Console.Write("nr nu e divizibil cu 3");
        }
    }
}
