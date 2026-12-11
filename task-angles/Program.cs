using System;

class Program
{
    static void Main()
    {
        int a, b, c;

        Console.Write("Enter first angle: ");
        a = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter second angle: ");
        b = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter third angle: ");
        c = Convert.ToInt32(Console.ReadLine());

        if (a > 0 && b > 0 && c > 0 && a + b + c == 180)
        {
            Console.WriteLine("Triangle is Valid");
        }
        else
        {
            Console.WriteLine("Triangle is Not Valid");
        }
    }
}