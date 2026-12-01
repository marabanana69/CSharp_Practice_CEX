using System;
class Program
{
    static void Main()
    {
        char text;
        Console.Write("text = ");
        text = char.Parse(Console.ReadLine());

        switch (text)
        {
            case 'a':
            case 'e':
            case 'i':
            case 'o':
            case 'u':
                Console.Write("Vocala");
                break;  
        }
        

        
    }
}