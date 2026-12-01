using System;
class Program
{
    static void Main()
    {
        Console.Write("Introduceți un caracter: ");
        char c = char.Parse(Console.ReadLine());

        if (char.IsDigit(c))
        {
            Console.WriteLine("cifra");
        }
        else if (char.IsLetter(c))
        {
            Console.WriteLine("litera");
        }
        else
        {
            Console.WriteLine("caracter special");
        }
    }
}
























