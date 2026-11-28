using System;

class Program
{
    static void Main(string[] args)
    {
        Fraction f1 = new Fraction();
        f1.SetTopNumber(1);
        f1.SetBottomNumber(1);   
        Console.WriteLine(f1.GetTopNumber());
        Console.WriteLine(f1.GetBottomNumber());

        Fraction f2 = new Fraction(6);
        f2.SetTopNumber(4);
        f2.SetBottomNumber(9);
        Console.WriteLine(f2.GetTopNumber());
        Console.WriteLine(f2.GetBottomNumber());

        Fraction f3 = new Fraction(6, 7);
        f3.SetTopNumber(3);
        f3.SetBottomNumber(4);
        Console.WriteLine(f3.GetTopNumber());
        Console.WriteLine(f3.GetBottomNumber());
    }
}