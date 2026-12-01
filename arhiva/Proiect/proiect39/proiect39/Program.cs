using System;
class Program
{
    static void Main()
    {
        string text;
        int pozitie;
        Console.WriteLine("Introdu un text:");
        text = Console.ReadLine();
        pozitie = text.IndexOf('a');

        Console.WriteLine("Pozitia este: " + pozitie);
    }
}