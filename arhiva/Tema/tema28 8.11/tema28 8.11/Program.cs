using System;
class Program
{
    static void Main()
    {
        double a, b, r;
        int n;
        Console.Write("a = ");
        a = double.Parse(Console.ReadLine());

        Console.Write("b = ");
        b = double.Parse(Console.ReadLine());

        Console.Write("c = ");
        n = int.Parse(Console.ReadLine());

        switch (n)
        {
            case 1:
                r = a + b;
                Console.WriteLine(r);
                break;

            case 2:
                r = a - b;
                Console.WriteLine(r);
                break;

            case 3:
                r = a * b;
                Console.WriteLine(r);
                break;

            case 4:
                r = a / b;
                Console.WriteLine(r);
                break;

            case 5:
                r = (a + b) / 2;
                Console.WriteLine(r);
                break;

            case 6:
                if (a > b)
                    Console.WriteLine(a);
                else
                    Console.WriteLine(b);
                break;
        }
    }
}
