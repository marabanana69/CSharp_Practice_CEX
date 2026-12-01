using System;
class Program
{
    static void Main()
    {
        int v;
        Console.Write("v = ");
        v = int.Parse(Console.ReadLine());

        if (v > 18)
        {
            Console.Write("major");
        }
        else
        {
            Console.Write("Minor");
        }
    }
}
