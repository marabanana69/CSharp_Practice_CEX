using System;
class Program
{
    static void Main()
    {
        float nota;
        Console.Write("nota = ");
        nota = int.Parse(Console.ReadLine());

        if (nota >= 5)
        {
            Console.WriteLine("Promovat");
        }
    }
}
