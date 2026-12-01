class Program
{
    static void Main()
    {
        int n;
        double a, b, ar;

        Console.Write("forma = ");
        n = int.Parse(Console.ReadLine());

        switch (n)
        {
            case 1:
                Console.Write("l = ");
                a = double.Parse(Console.ReadLine());
                ar = a * a;
                Console.WriteLine(ar);
                break;

            case 2:
                Console.Write("L = ");
                a = double.Parse(Console.ReadLine());

                Console.Write("l = ");
                b = double.Parse(Console.ReadLine());

                ar = a * b;
                Console.WriteLine(ar);
                break;

            case 3:
                Console.Write("b = ");
                a = double.Parse(Console.ReadLine());

                Console.Write("h = ");
                b = double.Parse(Console.ReadLine());

                ar = a * b / 2;
                Console.WriteLine(ar);
                break;

            case 4:
                Console.Write("r = ");
                a = double.Parse(Console.ReadLine());

                ar = 3.14 * a * a;
                Console.WriteLine(ar);
                break;
        }
    }
}
