using System;

class Program
{
    static void Main()
    {
        Console.Write("luna = ");
        int luna = int.Parse(Console.ReadLine());

        switch (luna)
        {
            case 1:
                Console.WriteLine("Ianuarie");
                break;
            case 2:
                Console.WriteLine("Februarie");
                break;
            case 3:
                Console.WriteLine("Martie");
                break;
            case 4:
                Console.WriteLine("Aprilie");
                break;
            case 5:
                Console.WriteLine("Mai");
                break;
            case 6:
                Console.WriteLine("Iunie");
                break;
            case 7:
                Console.WriteLine("Iulie");
                break;
            case 8:
                Console.WriteLine("August");
                break;
            case 9:
                Console.WriteLine("Septembrie");
                break;
            case 10:
                Console.WriteLine("Octombrie");
                break;
            case 11:
                Console.WriteLine("Noiembrie");
                break;
            case 12:
                Console.WriteLine("Decembrie");
                break;
        }
    }
}

