
using System;

namespace _04Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num, num1;

            Console.Write("Enter First Number: ");
            num = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Second Number: ");
            num1 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Addition = " + (num + num1));

            Console.WriteLine("Subtraction = " + (num - num1));

            Console.WriteLine("Multiplication = " + (num * num1));

            if (num1 != 0)
            {
                Console.WriteLine("Division = " + (num / (double)num1));

                Console.WriteLine("Modulus = " + (num % num1));
            }
            else
            {
                Console.WriteLine("Division by zero is not possible.");
            }

            Console.ReadKey();
        }
    }
}
