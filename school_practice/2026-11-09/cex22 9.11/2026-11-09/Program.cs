namespace Instructiuni
{
    class Program
{
        static void Main()
        {
            int n, i = 0, s = 0;

            n = int.Parse(Console.ReadLine());

            for (i = 0; i < n; i++)
            {
                if (i % 2 == 0)
                {
                    s = s + i;
                }

            }
            Console.Write(s);
        }
}
}
