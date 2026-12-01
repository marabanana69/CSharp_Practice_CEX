using System;
class Program
{
    static void Main()
    {
        int n;
        Console.Write("n = ");
        n = int.Parse(Console.ReadLine());

        if (n > 0 && n < 26)
        {
            Console.Write("Cat A");
        }
        else if (n >25 && n < 51)
        {
            Console.Write("Cat B");
        }
        else if (n > 50 && n < 76)
        {
            Console.Write("Cat C");
        }
        else if (n > 75 && n < 101)
        {
            Console.Write("Cat D");
        }
    }
}
