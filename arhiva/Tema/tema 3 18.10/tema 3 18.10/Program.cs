using System;
class Project
{
    static void Main()
    {
        string text;
        Console.WriteLine("Introdu un text:");
        text = Console.ReadLine();

        int nr = Convert.ToInt32(text);
        Console.WriteLine("Numarul convertit este: " + nr);
    }
}