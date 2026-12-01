using System;
using System.Data;
class Program
{
    static void Main()
    {
        string parola;
        Console.Write("Introduceti parola: ");
        parola = Console.ReadLine();

        if ( parola == "Csharp123")
        {
            Console.WriteLine("Acces permis");
        }
        else
        {
            Console.WriteLine("Acces interzis");
        }
    }
}