using System;
class Program
{
    static void Main()
    {
        int n;
        Console.Write("n = ");
        n = int.Parse(Console.ReadLine());

        if (n % 2 == 0)
        {
            Console.Write("Par");
        }
        else
        {
            Console.Write("Impar");
        }
    }
}
