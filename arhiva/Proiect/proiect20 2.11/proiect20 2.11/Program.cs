using System;
class Program
{
    static void Main()
    {
        int t;
        Console.Write("temp = ");
        t = int.Parse(Console.ReadLine());

        if (t < 0)
        {
            Console.Write("Inghetata");
        }
        else if (t > 0 && t < 20)
        {
            Console.Write("Rece");
        }
        else if (t > 20 && t < 41)
        {
            Console.Write("Calduta");
        }
        else if (t > 40)
        {
            Console.Write("Cald");
        }
    }
}
