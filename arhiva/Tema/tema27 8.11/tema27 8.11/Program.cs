class Program
{
    static void Main()
    {
        int n;
        Console.Write("nota = ");
        n = int.Parse(Console.ReadLine());

        switch (n)
        {
            case 1:
                Console.WriteLine("Foarte slab");
                break;

            case 2:
                Console.WriteLine("Slab");
                break;

            case 3:
                Console.WriteLine("Suficient");
                break;

            case 4:
                Console.WriteLine("Bine");
                break;

            case 5:
                Console.WriteLine("Foarte bine");
                break;

            default:
                Console.WriteLine("Calificativ invalid");
                break;
        }
    }
}
