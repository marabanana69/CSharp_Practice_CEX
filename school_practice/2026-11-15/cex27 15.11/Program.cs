namespace Instructiuni
{
    class Program
    {
        static void Main()
        {
            int n = int.Parse(Console.ReadLine());
            int p = 0;
            for (int i = 0; i < n; i++)
            {
                p = p * i;
            }
            Console.Write(p);
        }
    }
}