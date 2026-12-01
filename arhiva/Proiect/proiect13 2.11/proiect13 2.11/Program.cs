using System;
class Program
{
    static void Main()
    {
        int an;
        Console.Write("zile an = ");
        an = int.Parse(Console.ReadLine());

        if (an == 366)
        {
            Console.Write("An bisect");
        }
        else
        {
            Console.Write("Nu e an bisec");
        }
    }
}