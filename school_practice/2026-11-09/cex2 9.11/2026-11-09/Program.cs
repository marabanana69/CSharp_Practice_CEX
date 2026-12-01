namespace Instructiuni
{
    class Program
    {
        static void Main()
        {
            int i = 0;
            Console.Write("n = ");
            int n = int.Parse(Console.ReadLine());

            while (i < n)
            {
                Console.Write(i);
                i++;
            }
        }
    }
}
