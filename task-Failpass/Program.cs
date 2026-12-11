
using System;

namespace PassFail
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int marks;

            Console.WriteLine("Enter your marks:");
            marks = int.Parse(Console.ReadLine());

            if (marks >= 33)
            {
                Console.WriteLine("Congratulations! You are Passed");
            }
            else
            {
                Console.WriteLine("Sorry! You are Failed");
            }
        }
    }
}
