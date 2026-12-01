namespace instructiuni
{
    class Program
    {
        static void Main()
        {
            int n, i = 0;

            Console.Write("n = ");
            n = int.Parse(Console.ReadLine());

            while (i < n)
            {
                Console.Write(i);
                i = i + 5;
            }
        }
    }
}
