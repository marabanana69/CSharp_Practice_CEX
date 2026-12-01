using System;
class Program
{
     static void Main()
    {
        double s, b;
        int a;

        Console.Write("s = ");
        s = double.Parse(Console.ReadLine());

        Console.Write("a = ");
        a = int.Parse(Console.ReadLine());

        if (a >= 5)
        {
            b = s * 15 / 100;
            Console.Write(b);
        }
    }
}
