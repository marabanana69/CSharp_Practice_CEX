using System;
class Program
{
    static void Main()
{
        int a, b, c;
        Console.Write("a = ");
        a = int.Parse(Console.ReadLine());

        Console.Write("b = ");
        b = int.Parse(Console.ReadLine());

        Console.Write("c = ");
        c = int.Parse(Console.ReadLine());

        if (a + b > c || b + c > a || c + a > b)
        {
            Console.Write("Triunghi");
            if (a == c || a == b || b == c)
            {
                Console.Write("Isoscel");
            }
            else if (a == b && a == c)
            {
                Console.Write("Echilateral");
            }
            else
            {
                Console.Write("Oarecare");
            }
        }
        else
        {
            Console.Write("Nu poate fi triunghi");
        }

}
}
