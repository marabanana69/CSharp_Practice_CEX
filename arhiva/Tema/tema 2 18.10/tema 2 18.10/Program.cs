using System;
class Project
{
    static void Main()
    {
        float a;
        Console.WriteLine("a=");
        a = float.Parse(Console.ReadLine());

        int b = (int)a;
        Console.WriteLine("b=" + b);
    }
}