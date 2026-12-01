using System;
class Project
{
    static void Main()
    {
        int v;
        Console.Write("varsta = ");
        v = int.Parse(Console.ReadLine());

        if (v > 18)
        {
            Console.Write("Adult");
        }
        else
        {
            Console.Write("Minor");
        }

    }
}
