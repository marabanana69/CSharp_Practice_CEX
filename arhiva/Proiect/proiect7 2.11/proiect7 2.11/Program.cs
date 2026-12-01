using System;
class Program
{
    static void Main()
    {
        int n;
        Console.Write("n = ");
        n = int.Parse(Console.ReadLine());

        if (n % 5  == 0)
        {
            Console.Write("Nr e multiplu de 5");
        }
    }
}
