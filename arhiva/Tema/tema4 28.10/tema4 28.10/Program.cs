using System;
class Project
{
    static void Main()
    {
        char t;
        Console.Write("t =");
        t = char.Parse(Console.ReadLine());

        if (char.IsUpper(t))
        {
            Console.Write("Litera mare");
        }
    }
}
