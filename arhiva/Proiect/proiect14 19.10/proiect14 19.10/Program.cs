using System;
class Program
{
    static void Main()
    {
        int v;
        Console.Write("Introdu varsta");
        v = int.Parse(Console.ReadLine());
  
        if (v < 18)
        {
            Console.Write("Minor");
        }
        else
        {
            Console.Write("Major");
        }
    }
}
