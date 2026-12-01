using System;
class Program
{
    static void Main()
    {
        int n;
        Console.Write("n =");
        n = int.Parse(Console.ReadLine());

        if (n > 0)
        {
            Console.Write("pozitiv");
        }
        else if (n < 0)
        {
            Console.Write("negativ");
        }
        else
        {
            Console.Write("nul");
        }
    }
}

