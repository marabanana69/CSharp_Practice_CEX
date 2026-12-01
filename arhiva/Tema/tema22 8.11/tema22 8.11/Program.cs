using System;
class Program
{
    static void Main()
    {

        double t;

        Console.Write("t = ");
        t = double.Parse(Console.ReadLine());

        if (t < 11)
        {
            Console.WriteLine("Excelent");
        }
        else if (t <= 12)
        {
            Console.WriteLine("Foarte bine");
        }
        else if (t <= 14)
        {
            Console.WriteLine("Bine");
        }
        else
        {
            Console.WriteLine("Necesita antrenament");
        }

    }
}