using System;
class Program
{
    static void Main()
    {
        int nr;
        Console.WriteLine("nr = ");
        nr = int.Parse(Console.ReadLine());

        if (nr % 2 == 0)
        {
            Console.WriteLine("Numarul este par");
        }
        else
        {
            Console.WriteLine("Numarul este impar");
        }

        if (9 < nr && nr <100)
        {
            Console.WriteLine("Numarul este format din 2 cifre");
        }
        else
        {
            Console.WriteLine("Numarul nu este format din 2 cifre");
        }
    }
}


