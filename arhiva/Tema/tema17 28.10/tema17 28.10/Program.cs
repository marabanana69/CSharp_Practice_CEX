using System;
class Program
{
    static void Main()
    {
        float nota;
        Console.Write("introdu nota: ");
        nota = float.Parse(Console.ReadLine());

        if (nota >= 5)
        {
            Console.Write("promovat");
        }
        else
        {
            Console.Write("respins");
        }
    }
}
