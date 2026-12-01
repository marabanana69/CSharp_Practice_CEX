using System;
class Program
{
    static void Main()
    {
        int a, b;
        Console.WriteLine("a =");
        a = int.Parse(Console.ReadLine());

        Console.WriteLine("b = ");
        b = int.Parse(Console.ReadLine());

        Console.WriteLine("Perimetrul este" +((a+b)*2));
    }
}