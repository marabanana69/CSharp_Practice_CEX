using System;
class Program
{
    static void Main()
    {
        float n;
        Console.WriteLine("nota = ");
        n = float.Parse(Console.ReadLine());

        if (n >= 9)
        {
            Console.Write("Foarte bine!");
        }
        else if (n >= 7)
        {
            Console.Write("Bine");
        }
        else if (n >= 5)
        {
            Console.Write("Suficient");
        }
        else
        {
            Console.Write("Insuficient");
        }
    }
}
