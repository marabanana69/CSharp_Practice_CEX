using System;

class Program
{
    static void Main()
    {
        Console.Write("Scrieti un numar real(float) = ");
        float x = float.Parse(Console.ReadLine());

        int y = (int)x;

        Console.WriteLine("Numarul convertit in float este: ");
    }
}