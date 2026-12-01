using System;
class Program
{
    static void Main()
    {
        int nota;
        Console.Write("Nota = ");
        nota = int.Parse(Console.ReadLine());

        if (nota >= 5)
        {
            Console.WriteLine("Promovat");
        }
        else
        {
            Console.Write("Nepromovat");
        }
    }
}
