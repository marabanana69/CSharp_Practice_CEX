using System;
class Program
{
    static void Main()
    {
        float p;
        Console.WriteLine("Pret = ");
        p = float.Parse(Console.ReadLine());

        if (p > 500)
        {
            Console.WriteLine("Beneficiati de o oferta speciala");
        }
    }
}