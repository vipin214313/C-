
using System;

namespace DivisibleByThreeAndSeven
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num;

            Console.WriteLine("Enter a number:");
            num = int.Parse(Console.ReadLine());

            if (num % 3 == 0 && num % 7 == 0)
            {
                Console.WriteLine("Number is divisible by both 3 and 7");
            }
            else
            {
                Console.WriteLine("Number is not divisible by both 3 and 7");
            }
        }
    }
}
