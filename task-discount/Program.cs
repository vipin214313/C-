
using System;

class Program
{
    static void Main()
    {
        double amount, discount, finalAmount;

        Console.Write("Enter Purchase Amount: ");
        amount = Convert.ToDouble(Console.ReadLine());

        if (amount < 0)
        {
            Console.WriteLine("Invalid Purchase Amount");
        }
        else if (amount >= 20000)
        {
            discount = 20;
            finalAmount = amount - (amount * discount / 100);

            Console.WriteLine("Discount = " + discount + "%");
            Console.WriteLine("Discount Amount = " + (amount * discount / 100));
            Console.WriteLine("Final Amount = " + finalAmount);
        }
        else if (amount >= 10000)
        {
            discount = 15;
            finalAmount = amount - (amount * discount / 100);

            Console.WriteLine("Discount = " + discount + "%");
            Console.WriteLine("Discount Amount = " + (amount * discount / 100));
            Console.WriteLine("Final Amount = " + finalAmount);
        }
        else if (amount >= 5000)
        {
            discount = 10;
            finalAmount = amount - (amount * discount / 100);

            Console.WriteLine("Discount = " + discount + "%");
            Console.WriteLine("Discount Amount = " + (amount * discount / 100));
            Console.WriteLine("Final Amount = " + finalAmount);
        }
        else
        {
            discount = 5;
            finalAmount = amount - (amount * discount / 100);

            Console.WriteLine("Discount = " + discount + "%");
            Console.WriteLine("Discount Amount = " + (amount * discount / 100));
            Console.WriteLine("Final Amount = " + finalAmount);
        }
    }
}
