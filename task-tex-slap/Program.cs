
using System;

class Program
{
    static void Main()
    {
        double income, tax;

        Console.Write("Enter Annual Income: ");
        income = Convert.ToDouble(Console.ReadLine());

        if (income < 0)
        {
            Console.WriteLine("Invalid Income");
        }
        else if (income <= 250000)
        {
            tax = 0;
            Console.WriteLine("No Tax");
        }
        else if (income <= 500000)
        {
            tax = (income - 250000) * 5 / 100;
            Console.WriteLine("Income Tax = " + tax);
        }
        else if (income <= 1000000)
        {
            tax = 12500 + (income - 500000) * 20 / 100;
            Console.WriteLine("Income Tax = " + tax);
        }
        else
        {
            tax = 112500 + (income - 1000000) * 30 / 100;
            Console.WriteLine("Income Tax = " + tax);
        }
    }
}
