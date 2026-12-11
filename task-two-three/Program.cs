
using System;

class Program
{
    static void Main()
    {
        int num;

        Console.Write("Enter a number: ");
        num = Convert.ToInt32(Console.ReadLine());

        if (num % 2 == 0 && num % 3 == 0)
        {
            Console.WriteLine("Number is divisible by both 2 and 3");
        }
        else if (num % 2 == 0)
        {
            Console.WriteLine("Number is divisible by 2 only");
        }
        else if (num % 3 == 0)
        {
            Console.WriteLine("Number is divisible by 3 only");
        }
        else
        {
            Console.WriteLine("Number is not divisible by 2 or 3");
        }
    }
}
