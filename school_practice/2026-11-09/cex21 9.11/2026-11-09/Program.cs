namespace Instructiuni
{
    class Program
    {
        static void Main()
        {
            int n, i = 0, s = 0;

            n = int.Parse(Console.ReadLine());

            for (i = 1; i < n; i++)
            {
                s = s + i;
                
            }
            Console.Write(s);
        }
    }
}
