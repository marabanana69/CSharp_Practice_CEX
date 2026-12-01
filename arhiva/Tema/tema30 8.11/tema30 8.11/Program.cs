class Program
{
    static void Main()
    {
        double s, p;
        int n;
        Console.Write("s = ");
        s = double.Parse(Console.ReadLine());
        Console.Write("n = ");
        n = int.Parse(Console.ReadLine());

        switch (n)
        {
            case 1:
                Console.Write("p = ");
                p = double.Parse(Console.ReadLine());
                s = s + p;
                Console.WriteLine(s);
                break;

            case 2:
                Console.Write("p = ");
                p = double.Parse(Console.ReadLine());

                if (p <= s)
                {
                    s = s - p;
                    Console.WriteLine(s);
                }
                else
                    Console.WriteLine("Sold insuficient");
                break;

            case 3:
                Console.WriteLine(s);
                break;

            case 4:
                Console.WriteLine("Cont inchis");
                break;
        }
    }
}
