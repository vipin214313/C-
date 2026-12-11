
using System;

class Program
{
    static void Main()
    {
        int num;

        Console.Write("Enter a number: ");
        num = Convert.ToInt32(Console.ReadLine());

        if (num % 5 == 0 && num % 11 == 0)
        {
            Console.WriteLine("Number is divisible by both 5 and 11");
        }
        else
        {
            Console.WriteLine("Number is not divisible by both 5 and 11");
        }
    }
}
