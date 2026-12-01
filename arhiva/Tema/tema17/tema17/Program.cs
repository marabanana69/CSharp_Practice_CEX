using System;
class Program
{
    static void Main()
{
    float a, b, c;
    Console.WriteLine("Scrie primul nr.");
    a = float.Parse(Console.ReadLine());

    Console.WriteLine("Scrie al doilea nr.");
    b = float.Parse(Console.ReadLine());

    Console.WriteLine("Scrie al treilea nr.");
    c = float.Parse(Console.ReadLine());
    Console.WriteLine("Media aritmetica a celor trei numere este: " + (a + b + c) / 3);
}
}