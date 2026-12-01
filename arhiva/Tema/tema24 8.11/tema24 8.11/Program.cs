class Program
{
    static void Main(string[] args)
    {
        double a1, b1, a2, b2, x, y;

        Console.Write("a1 = ");
        a1 = double.Parse(Console.ReadLine());

        Console.Write("b1 = ");
        b1 = double.Parse(Console.ReadLine());

        Console.Write("a2 = ");
        a2 = double.Parse(Console.ReadLine());

        Console.Write("b2 = ");
        b2 = double.Parse(Console.ReadLine());

        if (a1 == a2 && b1 == b2)
            Console.WriteLine("dreptele sunt coincidente");
        else if (a1 == a2)
            Console.WriteLine("dreptele sunt paralele distincte");
        else
        {
            x = (b2 - b1) / (a1 - a2);
            y = a1 * x + b1;

            Console.WriteLine("dreptele sunt secante");
            Console.WriteLine("x = " + x);
            Console.WriteLine("y = " + y);
        }
    }
}
