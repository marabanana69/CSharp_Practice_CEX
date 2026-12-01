using System;
class Program
{
    static void Main()
    {
        Console.Write("Scrieti un numar int =");
        int x = int.Parse(Console.ReadLine());

        float y = x;
        Console.WriteLine("Numarul convertit in float este: " + y);
    }
}
