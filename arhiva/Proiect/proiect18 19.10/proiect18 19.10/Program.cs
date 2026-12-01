using System;
class Program
{
    static void Main()
    {
        float p;
        Console.Write("p =");
        p = float.Parse(Console.ReadLine());
        float s = 0;

        if (p >= 200)
        {
            s = 0;
            Console.WriteLine("Suma de plata este" + s);
        }
        else
        {
            s = p + 20;
            Console.Write("S de plata este" + s);
        }



    }
}