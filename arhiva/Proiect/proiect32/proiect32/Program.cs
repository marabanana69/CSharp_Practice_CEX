using System;
class Program
{
    static void Main()
    {
        double a;
        int b;

        Console.WriteLine("Introdu un nr");
        a = double.Parse(Console.ReadLine());

        b = (int)a;
        Console.WriteLine("Partea intreaga este " + b);
    }
}
