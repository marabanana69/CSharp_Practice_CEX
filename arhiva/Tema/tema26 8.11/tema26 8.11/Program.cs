class Program
{
    static void Main()
    {
        double s, r;
        int n;
        Console.Write("s = ");
        s = double.Parse(Console.ReadLine());
        Console.Write("n = ");
        n = int.Parse(Console.ReadLine());

        switch (n)
        {
            case 1:
                r = s / 5;
                Console.WriteLine(r);
                break;

            case 2:
                r = s / 4.6;
                Console.WriteLine(r);
                break;

            case 3:
                r = s / 5.8;
                Console.WriteLine(r);
                break;
        }
    }
}
