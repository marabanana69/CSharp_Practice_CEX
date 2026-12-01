using System;
class Program
{
    static void Main()
    {
        int nr;
        Console.Write("nr = ");
        nr = int.Parse(Console.ReadLine());

        if (nr % 5 == 0)
        {
            Console.WriteLine("nr e multiplu de 5");
        }
        else
        {
            Console.WriteLine("nr nu e multiplu de 5");
        }
    }
}
