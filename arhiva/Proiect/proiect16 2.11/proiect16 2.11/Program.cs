using System;
class Program
{
    static void Main()
    {
        float nota;
        Console.Write("nota = ");

        if (nota < 5)
        {
            Console.Write("Insuficient");
        }
        else if (nota >= 5 && nota < 7)
        {
            Console.Write("Suficient");
        }
        else if (nota >= 7 && nota < 9)
        {
            Console.Write("Bine");
        }
        else if (nota > 8 && nota < 10)
        {
            Console.Write("Foarte bine");
        }
    }
}

