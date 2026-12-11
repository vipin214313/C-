
using System;

class Program
{
    static void Main()
    {
        int age;

        Console.Write("Enter Your Age: ");
        age = Convert.ToInt32(Console.ReadLine());

        if (age < 0)
        {
            Console.WriteLine("Invalid Age");
        }
        else if (age <= 12)
        {
            Console.WriteLine("You are a Child");
        }
        else if (age <= 19)
        {
            Console.WriteLine("You are a Teenager");
        }
        else if (age <= 59)
        {
            Console.WriteLine("You are an Adult");
        }
        else
        {
            Console.WriteLine("You are a Senior Citizen");
        }
    }
}
