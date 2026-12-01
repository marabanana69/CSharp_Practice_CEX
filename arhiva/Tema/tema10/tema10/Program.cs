using System;
class Program
{
    static void Main()
    {
        float a;
        Console.WriteLine("a=");
        a = float.Parse(Console.ReadLine());

        double b = a;
        Console.WriteLine("Nr convertit in float este: " + b);
    }
}