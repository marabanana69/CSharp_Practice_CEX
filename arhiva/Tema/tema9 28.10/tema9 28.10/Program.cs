using System;
class Program
{
    static void Main()
    {
        int n;

        Console.Write("n = ");
        n = int.Parse(Console.ReadLine());
        int nr = n * n; 

        if (n > 0)
        {
            Console.Write(nr);
        }
        else
        {
            Console.Write(n);
        }
    }
}