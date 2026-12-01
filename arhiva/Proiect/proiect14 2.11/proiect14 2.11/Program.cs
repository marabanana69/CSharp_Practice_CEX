using System;
class Program
{
    static void Main()
    {
        int a, b;
        Console.Write("pret =");
        a = int.Parse(Console.ReadLine());
        Console.Write("suma = ");
        b = int.Parse(Console.ReadLine());

        if (a > b)
        {
            Console.Write("Nu se poate cumpara");
        }
        else
        {
            Console.Write("Se poate cumpara");
        }
    }
}
