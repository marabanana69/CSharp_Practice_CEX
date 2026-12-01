using System;
class Program
{
    static void Main()
    {
        double a;
        Console.WriteLine("a=");
       

        a = double.Parse(Console.ReadLine());

        int b = (int)a;
        Console.WriteLine("Nr convertit in int este" + b);
    }
}
