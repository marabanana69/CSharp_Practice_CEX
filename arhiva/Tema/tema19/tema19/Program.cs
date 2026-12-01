using System;
class Program
{
    static void Main()
    {
        int a;
        float b;

        Console.WriteLine("a=");
        a = int.Parse(Console.ReadLine());
        Console.WriteLine("b=");
        b = float.Parse(Console.ReadLine());

        Console.WriteLine(a.GetType());
        Console.WriteLine(b.GetType());
    }
}
