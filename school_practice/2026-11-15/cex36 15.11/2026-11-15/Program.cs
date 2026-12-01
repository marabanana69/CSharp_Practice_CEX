namespace Instructiuni
{
    class Program
    {
        static void Main()
        {
            int zr = 0;
            int n = int.Parse(Console.ReadLine());
            int[] v = new int[n];

            for (int i = 0; i < n; i++)
            {
                int nr = int.Parse(Console.ReadLine());
                if (nr == 0)
                {
                    zr = zr + 1;
                }
            }
            Console.Write(zr);
        }
    }
}
