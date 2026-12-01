using System;
class Program
{
    static void Main()
    {
        float pret;
        Console.WriteLine("Pretul produsului este: ");
        pret = float.Parse(Console.ReadLine());

        if (pret < 100)
        {
            Console.Write(pret);
        }
        else if(pret > 99 && pret < 300)
        {
            Console.Write(pret - (0,5 * pret));
        }
        else if(pret > 299)
        {
            Console.Write(pret - (0,1 * pret));
        }
    }
}