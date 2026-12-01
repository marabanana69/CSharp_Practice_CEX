namespace ThisHomeWork;

using ThisHomeWork.Probleme;


internal class Program
{
    static void Main(string[] args)
    {
        Console.Clear();
        Console.WriteLine("Select a problem to run (or 0 to exit):");
        Console.WriteLine("1. Problem 01");
        Console.WriteLine("2. Problem 02");
        Console.WriteLine("3. Problem 03");
        Console.WriteLine("4. Problem 04");
        Console.Write("\nChoice: ");

        string? choice = Console.ReadLine();
        Console.WriteLine();

        switch (choice)
        {
            case "1":
                Problem1.Run();
                break;
            case "2":
                Problem2.Run();
                break;
            case "3":
                Problem3.Run();
                break;
            case "4":
                Problem4.Run();
                break;
            case "0":
                return;
            default:
                Console.WriteLine("Invalid option.");
                break;
        }

        Console.WriteLine("\nPress any key to return to menu...");
        Console.ReadKey();




    }
}
