
using System;

class Program
{
    static void Main()
    {
        int age;
        double salary;

        Console.Write("Enter Your Age: ");
        age = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter Your Monthly Salary: ");
        salary = Convert.ToDouble(Console.ReadLine());

        if (age >= 21 && age <= 60 && salary >= 25000)
        {
            Console.WriteLine("You are Eligible for Bank Loan");
        }
        else
        {
            Console.WriteLine("You are Not Eligible for Bank Loan");
        }
    }
}
