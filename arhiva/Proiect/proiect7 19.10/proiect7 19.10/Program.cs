using System;
class Program
{
    static void Main()
    {
        int n;
        Console.WriteLine("n = ");
        n = int.Parse(Console.ReadLine());

        if (n % 5 == 0)
        {
            Console.WriteLine("n e divizibil cu 5");
        }
    }
}