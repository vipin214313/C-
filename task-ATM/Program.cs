
using System;

class Program
{
    static void Main()
    {
        double balance = 5000;
        double amount;
        int choice;

        Console.WriteLine("===== ATM MENU =====");
        Console.WriteLine("1. Check Balance");
        Console.WriteLine("2. Deposit");
        Console.WriteLine("3. Withdraw");
        Console.WriteLine("4. Exit");

        Console.Write("Enter Your Choice: ");
        choice = Convert.ToInt32(Console.ReadLine());

        switch (choice)
        {
            case 1:
                Console.WriteLine("Your Balance = " + balance);
                break;

            case 2:
                Console.Write("Enter Deposit Amount: ");
                amount = Convert.ToDouble(Console.ReadLine());

                if (amount > 0)
                {
                    balance = balance + amount;
                    Console.WriteLine("Amount Deposited Successfully!");
                    Console.WriteLine("Current Balance = " + balance);
                }
                else
                {
                    Console.WriteLine("Invalid Amount!");
                }
                break;

            case 3:
                Console.Write("Enter Withdraw Amount: ");
                amount = Convert.ToDouble(Console.ReadLine());

                if (amount > 0 && amount <= balance)
                {
                    balance = balance - amount;
                    Console.WriteLine("Please Collect Your Cash.");
                    Console.WriteLine("Remaining Balance = " + balance);
                }
                else
                {
                    Console.WriteLine("Insufficient Balance or Invalid Amount!");
                }
                break;

            case 4:
                Console.WriteLine("Thank You for Using ATM!");
                break;

            default:
                Console.WriteLine("Invalid Choice!");
                break;
        }
    }
}
