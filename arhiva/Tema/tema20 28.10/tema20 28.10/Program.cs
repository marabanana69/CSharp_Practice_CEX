using System;
class Program
{
    static void Main()
    {
        int an;
        Console.Write("an = ");
        an = int.Parse(Console.ReadLine());

        if (an == 366)
        {
            Console.Write("Anul e bisect.");
        }
        else
        {
            Console.Write("Anul nu e bisect.");

        }
    }
}
