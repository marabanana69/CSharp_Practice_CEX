using System;
class Program
{
    static void Main()
    {
        int t;
        Console.Write("Temperatura = ");
        t = int.Parse(Console.ReadLine());

        if (t < 0)
        {
            Console.WriteLine("Ger");
        }
        else if (t >= 0 && t <= 15)
        {
            Console.WriteLine("Racoare");
        }
        else if (t > 15 && t <= 25)
        {
            Console.WriteLine("Placut");
        }
        else
        {
            Console.WriteLine("Cald");
        }
    }
}
