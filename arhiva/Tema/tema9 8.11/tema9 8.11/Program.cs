using System;
class Program
{
    static void Main()
    {
        int n, a, b;

        Console.Write("n = ");
        n = int.Parse(Console.ReadLine());

        a = n / 100;
        b = n % 10;

        if (a > b)
            Console.Write("Prima cifra este mai mare");
        else
            Console.Write("Ultima cifra este mai mare sau egala");
    }
}