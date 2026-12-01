using System;
class Program
{
    static void Main()
    {
        class Program
    {
        static void Main(string[] args)
        {
            int n, a, b, c, d;

            Console.Write("Introduceti numarul: ");
            n = int.Parse(Console.ReadLine());

            a = n / 1000;
            b = n / 100 % 10;
            c = n / 10 % 10;
            d = n % 10;

            if (a == b && b == c && c == d)
                Console.WriteLine("Toate cifrele sunt egale");
            else if (a == d)
                Console.WriteLine("Prima si ultima cifra sunt egale");
            else
                Console.WriteLine("Nu exista aceste proprietati");
        }
    }
}
}
