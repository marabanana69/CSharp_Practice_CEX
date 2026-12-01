//1
//using System;
//class Program
//{
//    static void Main()
//    {
//        int n = int.Parse(Console.ReadLine());
//        int i = 0;
//        while(i < n)
//        {
//            Console.Write(i);
//            i++;
//        }
//   }
//}
//2

/* using System;
class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
            int i = 0;
        int s = 0;
            while(i < n)
           {
            s = s + i;  
            i++;
           }
        Console.Write(i);
    }
}
*/
//3

/*using System;
class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        int i = 2;
            while(i < n)
           {
               if (i % 2 == 0)
            {
                Console.Write(i);
                i++;
            } 
           }
    }
}
*/
//4

/*using System;
class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        int i = 1;
        int nr = 0;
        while (i < n)
        {
            nr = nr + 1;
            i++;
        }
        Console.Write(nr);
    }
}
*/

//5

/*using System;
class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        int i = 0;
        int p = 1;
        while (i < n)
        {
            p = p * i;
        }
        Console.Write(p);
    }
}
*/
//6

/*using System;
class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        int i = 1;
        while (n < i)
        {
            Console.Write(n);
            n--;
        }
    }
}
*/
//7

/*using System;
class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        int i = 2, s = 0;
        while (i < n)
        {
            s = s + i;
            i = i + 2;
        }
        Console.Write(s);
    }
}
*/
//8

/*using System;
class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        int i = 1, s = 0;
        while (i < n)
        {
            s = s + i;
            i = i + 2;
        }
        Console.Write(s);
    }
}
*/
//9

/*using System;
class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        int i = 0;
        while (i < n)
        {
            if (i % 5 == 0)
            {
                Console.Write(i);
                i++;
            }
        }
    }
}
*/
//10

/*using System;
class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        int max = int.Parse(Console.ReadLine());
        int i = 0;
        while (i < n)
        {
            int x = int.Parse(Console.ReadLine());
            if (x > max)
            {
                max = x;
            }
        }
        Console.Write(max);
    }
}
*/
//11

/*using System;
class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        for (int i = 1; i < n; i++)
        {
            Console.Write(i);
        }
    }
}
*/
//12

/*using System;
class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        for (int i = 1; i < n; i++)
        {
            Console.Write(i * i);
        }
    }
}
*/
//13

/*using System;
class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        int s = 0;
        for (int i = 1; i < n; i++)
        {
            s = s + i;
        }
        Console.Write(s);
    }
}
*/
//14

/*using System;
class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        for (int i = 1; i < n; i++)
        {
            if (i % 3 == 0)
            {
                Console.Write(i);
            }
        }
    }
}
*/
//15

/*using System;
class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        int s = 0;
        for (int i = 1; i < n; i++)
        {
            s = s + (i * i);
        }
        Console.Write(s);
    }
}
*/
//16

/*using System;
class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        for (int i = n; i > 1; i--)
        {
            Console.Write(i);
        }
    }
}
*/
//17

/*using System;
class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        double s = 0;
        for (int i = 0; i < n; i++)
        {
            s = s + double.Parse(Console.ReadLine());
        }
        double ma = 0;
        ma = s / n;
    }
}
*/
//18

/*using System;
class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        int nr = 0;
        for (int i = 1; i < n; i++)
        {
            int x = int.Parse(Console.ReadLine());
            if (x > 0)
            {
                nr = nr + 1;
            }
        }
    }
}
*/
//19

/*using System;
class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        for (int i = 1; i <= 10; i++)
        {
            Console.Write(i * n);
        }
    }
}
*/
//20

/*using System;
class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        int s = 0;
        for (int i = 1; i < n; i++)
        {
            if (i % 5 == 0)
            {
                s = s + i;
            }
        }
        Console.Write(s);
    }
}
*/
//21

/*using System;
class Program
{
    static void Main() {
        int n = int.Parse(Console.ReadLine());
        int[] v = new int[n];
        for (int i = 0; i < n; i++)
        {
            v[i] = int.Parse(Console.ReadLine());
            Console.Write(v[i]);
        }
    }
}
*/
//22

/*using System;
class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        int[] v = new int[n];
        int s = 0;
        for (int i = 0; i < n; i++)
        {
            v[i] = int.Parse(Console.ReadLine());
            s = s + v[i];
        }
        Console.Write(s);
    }
}
*/
//23

/*using System;
class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        int[] v = new int[n];
        for (int i = 0; i < n; i++)
        {
            v[i] = int.Parse(Console.ReadLine());
        }
        int max = v[0];
        for (int i = 1; i < n; i++)
        {
            if (v[i] > max)
            {
                max = v[i];
            }
         
        }
        Console.Write(max);
        }
}
 */
//24

/*using System;
class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        int[] v = new int[n];

        for(int i = 0; i < n; i++)
        {
            v[i] = int.Parse(Console.ReadLine());
        }
        int min = v[0];

        for(int i = 1; i < n; i++)
        {
            if (v[i] < min)
            {
                min = v[i];
            }
            Console.Write(min);
        }
    }
}
*/
//25

/*using System;
class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        int[] v = new int[n];
        int s = 0;

        for (int i = 0; i<n; i++)
        {
            v[i] = int.Parse(Console.ReadLine());
            s = s + v[i];
        }
        double me = (double)s / n;
        Console.Write(me);
    }
}
*/
//26

/*using System;
class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        int[] v = new int[n];
        int p = 0;

        for(int i = 0; i < n; i++)
        {
            v[i] = int.Parse(Console.ReadLine());

            if (v[i] % 2 == 0)
            {
                p = p + 1;
            }
            Console.Write(p);
        }

    }
}
*/
//27

/*using System;
class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        int[] v = new int[n];
        int im = 0;

        for(int i = 0; i < n; i++)
        {
            v[i] = int.Parse(Console.ReadLine());
            if (v[i] % 2 == 0)
            {
                im = im + 1;
            }
        }
        Console.Write(im);
    }
}
*/
//28

/*using System;
class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        int[] v = new int[n];
        for (int i = 0; i < n; i++)
        {
            v[i] = int.Parse(Console.ReadLine());
            if (v[i] < 0)
            {
                v[i] = 0;
            }
        }
        for (int i = 0; i < n; i++)
        {
            Console.Write(v[i]);
        }
    }
}
*/
//29

/*using System;
class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        int[] v = new int[n];

        for(int i = 0; i < n; i++)
        {
            v[i] = int.Parse(Console.ReadLine());
            if (v[i] < 0)
            {
                v[i] = 0;
            }
        }
        for(int i = 0; i < n; i++)
        {
            Console.Write(v[i]);
        }

    }
}
*/
//30

/*using System;
class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        int[] v = new int[n];

        for(int i = 0; i < n; i++)
        {
            v[i] = int.Parse(Console.ReadLine());
        }
        int pmax = 0;

        for(int i = 1; i< n; i++)
        {
            if (v[i] > pmax)
            {
                pmax = i;
            }
        }
        Console.Write(v[pmax]);
    }
}
*/
//31

/*using System;
class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        int[] v = new int[n];

        for (int i = 0; i < n; i++)
        {
            v[i] = int.Parse(Console.ReadLine());
        }
        foreach (int element in v)
        {
            Console.Write(element);
        }
    }
}
*/
//32

/*class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        int s = 0;
        int[] v = new int[n];

        foreach (int element in v)
        {
            s = s + element;
        }
        Console.Write(s);
    }
}
*/
//33

/*using System;
class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        int[] v = new int[n];
        int nr = 0;

        for (int i = 0; i < n; i++)
        {
            v[i] = int.Parse(Console.ReadLine());

        }

        foreach (int element in v)
        {
            if (element > 10)
            {
                nr = nr + 1;
            }
        }
        Console.Write(nr);
    }
}
*/
//34

/*using System;
class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        int[] v = new int[n];
        int max = 0;

        for (int i = 0; i < n; i++)
        {
            v[i] = int.Parse(Console.ReadLine());

        }

        foreach (int element in v)
        {
            if (element > max)
            {
                max = element;
            }
        }
        Console.Write(max);
    }
}
*/
//35

/*using System;
class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        int[] v = new int[n];
        int s = 0;

        for (int i = 0; i < n; i++)
        {
            v[i] = int.Parse(Console.ReadLine());

        }

        foreach (int element in v)
        {
            if (element % 2 == 0)
            {
                s = s + element;
            }
        }
        Console.Write(s);
    }
}
*/
//36

/*using System;

class Program
{
    static void Patrat(int n)
    {
        Console.WriteLine(n * n);
    }
}
*/
//37

/*using System;
class Program
{
    static void Suma(int a, int b)
    {
        Console.Write(a + b);
    }
}
*/
//38

/*using System;
class Program
{
    static int Suma(int[] v)
    {
        int s = 0;

        foreach (int x in v)
        {
            s = s + x;
        }
        Console.Write(s);
    }
}
*/
//39

/*using System;
class Program
{
    static int Aduna(int a, int b)
    {
        return a + b;
    }

    static double Aduna(double a, double b)
    {
        return a + b;
    }
}
*/
//40

/*using System;

class Program
{
    static void Afiseaza(int n)
    {
        Console.WriteLine(n);
    }

    static void Afiseaza(string text)
    {
        Console.WriteLine(text);
    }
}
*/