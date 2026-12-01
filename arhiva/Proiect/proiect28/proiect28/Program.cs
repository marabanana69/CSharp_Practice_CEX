using System;
class   Program
{
    static void Main()
    {
        int a;
        double b;
        char c;
        bool d;

        Console.WriteLine("a =");
        a = int.Parse(Console.ReadLine());
        Console.WriteLine("b =");
        b = double.Parse(Console.ReadLine());
        Console.WriteLine("c =");
        c = char.Parse(Console.ReadLine());
        Console.WriteLine("d =");
        d = bool.Parse(Console.ReadLine());

        Console.WriteLine(a);
        Console.WriteLine(b);
        Console.WriteLine(c);
        Console.WriteLine(d);

    }
}
