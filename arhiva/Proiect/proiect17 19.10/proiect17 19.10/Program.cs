using System;
class Program
{
    static void Main()
    {
        int n;
        Console.WriteLine("n = ");
        n = int.Parse(Console.ReadLine());

        if (n % 3 == 0)
        {
            Console.WriteLine("N e divizibil cu 3");
        }
        else
        {
            Console.WriteLine("N nu e divizibil cu 3");
        }
    }
}
