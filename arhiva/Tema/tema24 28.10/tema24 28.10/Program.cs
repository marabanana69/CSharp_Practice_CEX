using System;
class Program
{
    static void Main()
    {
        int t;
        Console.Write("t = ");
        t = int.Parse(Console.ReadLine());

        if (t < 0)
        {
            Console.Write("Inghet");
        }
        else if (t > 0 && t <= 15)
        {
            Console.Write("Rece");
        }
        else if (t>= 16 && t<30) 
        {
            Console.Write("Cald");
        }
        else
        {
            Console.Write("Foarte cald");
        }
    }
}
