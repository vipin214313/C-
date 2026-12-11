
using System;

class Program
{
    static void Main()
    {
        int a, b, c;

        Console.Write("Enter first side: ");
        a = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter second side: ");
        b = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter third side: ");
        c = Convert.ToInt32(Console.ReadLine());

        if (a <= 0 || b <= 0 || c <= 0 ||
            a + b <= c || a + c <= b || b + c <= a)
        {
            Console.WriteLine("Invalid Triangle");
        }
        else if (a == b && b == c)
        {
            Console.WriteLine("Equilateral Triangle");
        }
        else if (a == b || b == c || a == c)
        {
            Console.WriteLine("Isosceles Triangle");
        }
        else
        {
            Console.WriteLine("Scalene Triangle");
        }
    }
}
