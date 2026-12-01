using System;
class Program
{
    static void Main()
    {
        int n;
        Console.WriteLine("n = ");
        n = int.Parse(Console.ReadLine());

        if (n > 0)
        {
            Console.WriteLine("N este pozitiv");
        }
        else
        {
            Console.Write("N este negativ");
        }
    }
}
