using System;
class Program
{
    static void Main()
    {
        char c;
        Console.Write("char = ");
        c = char.Parse(Console.ReadLine());

        if (c == 'a' || c == 'e' || c == 'i' || c == 'o'|| c == 'u')
            {
            Console.Write("Caracterul este vocala");
        }
        else
        {
            Console.Write("Caracterul e consoana");
        }
    }
}
