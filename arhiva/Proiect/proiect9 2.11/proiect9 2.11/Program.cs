using System;
class Program
{
    static void Main()
    {
        int a;
        Console.Write("a = ");
        a = int.Parse(Console.ReadLine());

        if (a > 0)
        {
            Console.Write("pozitiv");
        }
        else
        {
            Console.Write("negativ");
        }
    }
}
