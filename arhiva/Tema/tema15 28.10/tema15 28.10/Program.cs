using System;
class Program
{
    static void Main()
    { 
        char a;
        Console.Write("a = ");
        a = char.Parse(Console.ReadLine());

        if (char.IsLetter(a))
        {
            Console.Write("litera");
        }
        else
        {
            Console.Write("nu e litera");
        }
    }
}

