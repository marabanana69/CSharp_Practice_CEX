using System;
class Program
{
    static void Main()
    {
        int nr;
        Console.Write("nr = ");
        nr = int.Parse(Console.ReadLine());
        int c;
        c = nr // 10;

        if (c != 0)
        {
            Console.Write("Nr de o cifra");
        }
        else
        {
            Console.Write("Nr de mai multe cifere");
        }
    }
        }
