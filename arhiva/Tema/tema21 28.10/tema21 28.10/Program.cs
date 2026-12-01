using System;
class Program
{
    static void Main()
    {
        int n;
        Console.Write("nr = ");
        n = int.Parse(Console.ReadLine());

        if (n > 0)
        {
            Console.Write("Nr e pozitiv");
        }
        else if (n < 0)
        {
            Console.Write("Nr e negativ");
        }
        else
        {
            Console.Write("Nr e nul");
        }
    }
}
