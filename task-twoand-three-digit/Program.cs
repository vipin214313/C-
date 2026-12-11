
using System;

class Program
{
    static void Main()
    {
        int num;

        Console.Write("Enter a number: ");
        num = Convert.ToInt32(Console.ReadLine());

        if (num >= 10 && num <= 99)
        {
            Console.WriteLine("Two Digit Number");
        }
        else if (num >= 100 && num <= 999)
        {
            Console.WriteLine("Three Digit Number");
        }
        else if (num >= 1000 && num <= 9999)
        {
            Console.WriteLine("Four Digit Number");
        }
        else
        {
            Console.WriteLine("Number is not a 2, 3 or 4 digit number");
        }
    }
}
