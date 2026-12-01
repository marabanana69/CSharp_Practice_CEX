using System;
class Program
{
    static void Main()
    {
        int n;
        Console.Write("salariu = ");
        n = int.Parse(Console.ReadLine());
        int b = 0;

        if (n < 3000)
        {
            b = 5 / 100 * n;
        }
        else if (n > 3000 && n < 5000)
        {
            b = 10 / 100 * n;
        }
        else if (n > 5000)
        {
            b = 15 / 100 * n;
        }
        Console.Write(n + b);
    }
}
