namespace Instructiuni
{
    class Program
    {
        static void Main()
        {
            int n = int.Parse(Console.ReadLine());
            int nr = 0;

            for (int i = 0; i < n; i++)
            {
                nr = nr + 1;
            }
            Console.Write(nr);

        }
    }
}
