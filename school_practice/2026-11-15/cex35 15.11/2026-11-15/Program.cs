namespace Instructiuni
{
    class Program
    {
        static void Main()
        {
            int n = int.Parse(Console.ReadLine());
            int[] v = new int[n];
            int ind = 0, a = 0;
            double fin = 0;

            for (int i = 0; i < n; i++)
            {
                v[i] = int.Parse(Console.ReadLine());
                ind = ind + 1;
                a = a + v[i];
                
                
            }
            fin = a / ind;
            Console.Write(fin);
        }
    }
}
