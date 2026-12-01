namespace Instructiuni
{
    class Program
    {
        static void Main()
        {
            int x, nr = 0;
            int n = int.Parse(Console.ReadLine());
            int[] v = new int[n];

            for (int i = 0; i < n; i++)
            {
                v[i] = int.Parse(Console.ReadLine());
                x = int.Parse(Console.ReadLine());
                if (x == v[i])
                {
                    nr = nr + 1;          
                }
                Console.Write(nr);

            }
        }
    }
}
