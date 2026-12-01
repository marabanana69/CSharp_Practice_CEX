using System;

class Program
{
    static void Main()
    {
        Console.Write("Scrieti un nr. (ca text): ");
        string text = Console.ReadLine();
        int numar = int.Parse(text);
        Console.WriteLine("Numarul convertit in int este:" + numar);
    }
}