namespace Instructiuni
{ 
    class Program
    {
        static void Main()
        {
            int n = int.Parse(Console.ReadLine());
            int[] v = new int[n];

            for (int i = 0; i < n; i++)
                v[i] = int.Parse(Console.ReadLine());

            int min = v[0];
            for (int i = 1; i < n; i++)
            {
                if (v[i] < min)
                    min = v[i];
            }

            Console.WriteLine(min);
        }
    }
}