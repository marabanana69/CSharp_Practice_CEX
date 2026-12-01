using System;
class Program
{
    static void Main()
    {
        float x;
        Console.WriteLine("Introdu un nr");
        x = float.Parse(Console.ReadLine());

        int y = (int)x;
        Console.WriteLine("Numarul intreg este: " + y);

    }
}