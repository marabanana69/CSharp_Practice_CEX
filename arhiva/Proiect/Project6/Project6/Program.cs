using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Scrieti un numar: ");
        string text = Console.ReadLine();

        int numar = int.Parse(text);

        Console.WriteLine("Tipul variabilei este:" + numar.GetType());
    }
}