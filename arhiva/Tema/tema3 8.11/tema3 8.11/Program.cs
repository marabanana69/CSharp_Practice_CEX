using System;
class Program
{
    static void Main()
    {
        int n;
        Console.Write("n = ");
        n = int.Parse(Console.ReadLine());

       if (n >= 100 && n <= 999 && n % 2 == 0)
        {
            Console.WriteLine(n / 100);
        }
    }
}
