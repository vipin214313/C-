using System;

class Program
{
    static void Main()
    {
        int units;
        double bill;

        Console.Write("Enter electricity units: ");
        units = Convert.ToInt32(Console.ReadLine());

        if (units <= 100 && units >= 0)
        {
            bill = units * 5;
        }
        else if (units <= 200)
        {
            bill = (100 * 5) + (units - 100) * 7;
        }
        else if (units <= 300)
        {
            bill = (100 * 5) + (100 * 7) + (units - 200) * 10;
        }
        else
        {
            bill = (100 * 5) + (100 * 7) + (100 * 10) + (units - 300) * 12;
        }

        if (units >= 0)
        {
            Console.WriteLine("Total Electricity Bill = Rs. " + bill);
        }
        else
        {
            Console.WriteLine("Invalid Units");
        }
    }
}