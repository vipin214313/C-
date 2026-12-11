
using System;

namespace VotingEligibility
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
                Console.WriteLine("You are eligible to vote");
            }
            else
            {
                Console.WriteLine("You are not eligible to vote");
            }
        }
    }
}
