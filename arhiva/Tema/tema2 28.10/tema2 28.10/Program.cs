using System;
class Program
{
    static void Main()
    {
        float v;
        Console.WriteLine("v = ");
        v = float.Parse(Console.ReadLine());

        if (v >= 18)
        {
            Console.Write("Major");
        }
    }
}
