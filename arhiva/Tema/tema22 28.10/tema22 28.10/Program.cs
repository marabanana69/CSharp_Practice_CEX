using System;
class Program
{
    static void Main()
    {
        float m;
        Console.Write("media = ");
        m = float.Parse(Console.ReadLine());

        if (m >= 9)
        {
            Console.Write("Foarte bine");
        }
        else if (m >= 7)
        {
            Console.Write("Bine");
        }
        else if (m >= 5)
        {
            Console.Write("Suficient");
        }
        else
        {
            Console.Write("Insuficient");
        }
    }
}
