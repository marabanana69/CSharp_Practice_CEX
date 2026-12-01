using System;
class Program
{
    static void Main()
    {
        double m, p;

        Console.Write("m = ");
        m = double.Parse(Console.ReadLine());

        Console.Write("p = ");
        p = double.Parse(Console.ReadLine());

        if (m >= 9 && p >= 90)
            Console.Write("Poate participa");
        else
            Console.Write("Nu poate participa");
    }
}
