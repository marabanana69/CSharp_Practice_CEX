using System;
class Program 
{
    static void Main()
    {
        int n;
        Console.Write("n =");
        n = int.Parse(Console.ReadLine());
        int c1 = n % 10;
        int c2 = ((n / 10) % 10);
        int c3 = n / 100;

        if (n % 3 == 0 & n % 5 == 0)
        {
            Console.Write(c1 + c2 + c3);
        }
    }
}

