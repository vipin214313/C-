
using System;

class Program
{
    static void Main()
    {
        int a, b, c;

        Console.Write("Enter First Number: ");
        a = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter Second Number: ");
        b = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter Third Number: ");
        c = Convert.ToInt32(Console.ReadLine());

        if (a == b && b == c)
        {
            Console.WriteLine("All Three Numbers Are Equal");
        }
        else
        {
            Console.WriteLine("All Three Numbers Are Different or Not Equal");
        }
    }
}
