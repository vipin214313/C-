
using System;

class Program
{
    static void Main()
    {
        int choice;
        double a, b, result;

        Console.WriteLine("===== ARITHMETIC CALCULATOR =====");
        Console.WriteLine("1. Addition");
        Console.WriteLine("2. Subtraction");
        Console.WriteLine("3. Multiplication");
        Console.WriteLine("4. Division");
        Console.WriteLine("5. Modulus");

        Console.Write("Enter Your Choice: ");
        choice = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter First Number: ");
        a = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter Second Number: ");
        b = Convert.ToDouble(Console.ReadLine());

        switch (choice)
        {
            case 1:
                result = a + b;
                Console.WriteLine("Addition = " + result);
                break;

            case 2:
                result = a - b;
                Console.WriteLine("Subtraction = " + result);
                break;

            case 3:
                result = a * b;
                Console.WriteLine("Multiplication = " + result);
                break;

            case 4:
                if (b != 0)
                {
                    result = a / b;
                    Console.WriteLine("Division = " + result);
                }
                else
                {
                    Console.WriteLine("Cannot Divide by Zero!");
                }
                break;

            case 5:
                if (b != 0)
                {
                    result = a % b;
                    Console.WriteLine("Modulus = " + result);
                }
                else
                {
                    Console.WriteLine("Cannot Divide by Zero!");
                }
                break;

            default:
                Console.WriteLine("Invalid Choice!");
                break;
        }
    }
}
