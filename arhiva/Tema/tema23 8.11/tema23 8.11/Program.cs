class Program
{
    static void Main()
    {
        double s, p, t;
        int c;

        Console.Write("s =  ");
        s = double.Parse(Console.ReadLine());

        Console.Write("c = ");
        c = int.Parse(Console.ReadLine());

        if (c == 4)
            p = s * 20 / 100;
        else if (c == 3)
            p = s * 15 / 100;
        else if (c == 2)
            p = s * 5 / 100;
        else
            p = 0;

        t = s + p;

        Console.WriteLine(p);
        Console.WriteLine(t);
    }
}
