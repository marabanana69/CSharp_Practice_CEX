namespace ThisHomeWork;

using ThisHomeWork.Probleme;


internal class Program
{
    static void Main(string[] args)
    {
        Console.Clear();
        Console.WriteLine("Selecteaza o tema pe care sa o rulezi (sau 0 pentru a iesi):");
        Console.WriteLine("1. Problema 01");
        Console.WriteLine("2. Problema 02");
        Console.WriteLine("3. Problema 03");
        Console.WriteLine("4. Problema 04");
        Console.WriteLine("5. Problema 05");
        Console.WriteLine("6. Problema 06");
        Console.WriteLine("7. Problema 07");
        Console.WriteLine("8. Problema 08");
        Console.WriteLine("9. Problema 09");
        Console.WriteLine("10. Problema 10");
        Console.WriteLine("11. Problema 11");
        Console.WriteLine("12. Problema 12");
        Console.WriteLine("13. Problema 13");
        Console.WriteLine("14. Problema 14");
        Console.WriteLine("15. Problema 15");
        Console.WriteLine("16. Problema 16");
        Console.WriteLine("17. Problema 17");
        Console.WriteLine("18. Problema 18");   
        Console.WriteLine("19. Problema 19");
        Console.WriteLine("20. Problema 20");
        Console.WriteLine("21. Problema 21");
        Console.WriteLine("22. Problema 22");
        Console.WriteLine("23. Problema 23");  
        Console.WriteLine("24. Problema 24");
        Console.WriteLine("25. Problema 25");
        Console.WriteLine("26. Problema 26");
        Console.WriteLine("27. Problema 27");
        Console.WriteLine("28. Problema 28");
        Console.WriteLine("29. Problema 29");
        Console.WriteLine("30. Problema 30");
        Console.WriteLine("31. Problema 31");
        Console.WriteLine("32. Problema 32");
        Console.WriteLine("33. Problema 33");
        Console.WriteLine("34. Problema 34");
        Console.WriteLine("35. Problema 35");
        Console.WriteLine("36. Problema 36");
        Console.WriteLine("37. Problema 37");
        Console.WriteLine("38. Problema 38");
        Console.WriteLine("0. Iesire");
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
            case "5":
                Problem5.Run();
                break;
            case "6":
                Problem6.Run();
                break;
            case "7":
                Problem7.Run();
                break;
            case "8":
                Problem8.Run();
                break;
            case "9":
                Problem9.Run();
                break;
            case "10":
                Problem10.Run();
                break;
            case "11":
                Problem11.Run();
                break;
            case "12":
                Problem12.Run();
                break;
            case "13":
                Problem13.Run();
                break;
            case "14":
                Problem14.Run();
                break;
            case "15":
                Problem15.Run();
                break;
            case "16":
                Problem16.Run();
                break;
            case "17":
                Problem17.Run();
                break;
            case "18":
                Problem18.Run();
                break;
            case "19":
                Problem19.Run();
                break;
            case "20":
                Problem20.Run();
                break;
            case "21":
                Problem21.Run();
                break;
            case "22":
                Problem22.Run();
                break;
            case "23":
                Problem23.Run();
                break;
            case "24":
                Problem24.Run();
                break;
            case "25":
                Problem25.Run();
                break;
            case "26":
                Problem26.Run();
                break;
            case "27":
                Problem27.Run();
                break;
            case "28":
                Problem28.Run();
                break;
            case "29":
                Problem29.Run();
                break;
            case "30":
                Problem30.Run();
                break;
            case "31":
                Problem31.Run();
                break;
            case "32":
                Problem32.Run();
                break;
            case "33":
                Problem33.Run();
                break;
            case "34":
                Problem34.Run();
                break;
            case "35":
                Problem35.Run();
                break;
            case "36":
                Problem36.Run();
                break;
            case "37":
                Problem37.Run();
                break;
            case "38":
                Problem38.Run();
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
