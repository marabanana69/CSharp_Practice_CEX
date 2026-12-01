using System;
class Program
{
    static void Main()
    {
        int n;
        Console.WriteLine("n = ");
        n = int.Parse(Console.ReadLine());

        if (n % 2 == 0)
        {
            Console.WriteLine("Nr. e par");
        }
        else
        {
            Console.WriteLine("Nr. e impar");
        }
    }
}
