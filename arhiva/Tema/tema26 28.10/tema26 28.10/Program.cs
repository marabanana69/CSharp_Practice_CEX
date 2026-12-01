using System;
class Program
{
    static void Main()
    {
        Console.Write("Viteza: ");
        int v = int.Parse(Console.ReadLine());

        if (v < 50)
        {
            Console.WriteLine("mică");
        }
        else if (v <= 100)
        {
            Console.WriteLine("medie");
        }
        else
        {
            Console.WriteLine("mare");
        }
    }
}

