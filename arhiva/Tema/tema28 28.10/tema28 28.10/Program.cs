using System;
class Program
{
    static void Main()
    {
        int luna;
        Console.Write("nr lunii = ");
        luna = int.Parse(Console.ReadLine());

        if (luna == 12 || luna == 1 || luna == 2)
        {
            Console.WriteLine("Iarna");
        }
        else if (luna >= 3 && luna <= 5)
        {
            Console.WriteLine("Primăvara");
        }
        else if (luna >= 6 && luna <= 8)
        {
            Console.WriteLine("Vara");
        }
        else if (luna >= 9 && luna <= 11)
        {
            Console.WriteLine("Toamna");
        }




    }
}
