using System;
class Program
{
    static void Main()
    {
        int a, b;
        Console.WriteLine("a=");
        a = int.Parse(Console.ReadLine());
        Console.WriteLine("b=");
        b = int.Parse(Console.ReadLine());

        int s = a + b;
        Console.WriteLine("s=" + s);
        int d = a - b;
        Console.WriteLine("d=" + d);

        if (b != 0)
        {
            Console.WriteLine("Nr e diferit de 0");
        }
        else
        {
            Console.WriteLine("Nr nu e diferit de 0");
        }

        int i = a / b;
        Console.WriteLine("i=" + i);
    }
}