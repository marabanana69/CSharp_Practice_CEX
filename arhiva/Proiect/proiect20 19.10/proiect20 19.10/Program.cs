using System;
class Program
{
    static void Main()
    {
        int n;
        Console.Write("N = ");
        n = int.Parse(Console.ReadLine());

        if (n < 0)
        {
            Console.WriteLine("Nr e negativ");
        }
        else if (n > 0)
        {
             Console.WriteLine("Nr e pozitiv");
        }
        else
        {
            Console.WriteLine("Nr e egal cu 0");
        }




    }
}
