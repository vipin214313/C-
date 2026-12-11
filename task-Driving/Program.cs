
using System;

namespace DrivingLicence
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int age;

            Console.WriteLine("Enter your age:");
            age = int.Parse(Console.ReadLine());

            if (age >= 18)
            {
                Console.WriteLine("You are eligible for driving licence");
            }
            else
            {
                Console.WriteLine("You are not eligible for driving licence");
            }
        }
    }
}
