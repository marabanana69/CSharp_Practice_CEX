using System;
using System.Runtime.CompilerServices;
class Program
{
    static void Main()
    {
        int nr;
        Console.Write("n = ");
        nr = int.Parse(Console.ReadLine());

        switch(nr)
        {
            case 1:
                Console.WriteLine("Luni");
                break;
            case 2:
                Console.Write("Marti");
                break;
            case 3:
                Console.Write("Miercuri");
                break;
            case 4:
                Console.Write("Joi");
                break;
            case 5:
                Console.Write("Vineri");
                break;
            case 6:
                Console.Write("Sambata");
                break;
            case 7:
                Console.Write("Duminica");
                break;
        }
    }
}
