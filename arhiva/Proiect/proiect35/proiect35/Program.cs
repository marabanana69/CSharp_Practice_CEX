using System;
class Program
{
    static void Main()
    {
        string text;
        Console.WriteLine("Introdu un text: ");
        text = Console.ReadLine();

        Console.WriteLine(text.ToLower());
    }
}
