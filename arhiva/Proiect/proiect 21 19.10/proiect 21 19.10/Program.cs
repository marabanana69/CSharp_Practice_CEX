using System;
class Program
{
    static void Main()
    {
        float n;
        Console.WriteLine("Introduceti nota: ");
        n = float.Parse(Console.ReadLine());

        if (n < 5)
        {
            Console.WriteLine("Insuficient");
        }
        else if (n == 5)
        {
            Console.WriteLine("Suficient");
        }
        else if (n <= 6 && n >= 8)
        {
            Console.WriteLine("Bine");

        }
        else if (n <= 9 && n >= 10)
        {
            Console.WriteLine("Foarte bine");
        }
        else
        {
            Console.WriteLine("Nota invalida");

        }
    }
}
