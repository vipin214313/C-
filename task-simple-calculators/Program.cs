
using System;

class Program
{
    static void Main()
    {
        int num1, num2;
        char op;

        Console.Write("Enter First Number: ");
        num1 = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter Second Number: ");
        num2 = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter Operator (+, -, *, /): ");
        op = Convert.ToChar(Console.ReadLine());

        switch (op)
        {
            case '+':
                Console.WriteLine("Addition = " + (num1 + num2));
                break;

            case '-':
                Console.WriteLine("Subtraction = " + (num1 - num2));
                break;

            case '*':
                Console.WriteLine("Multiplication = " + (num1 * num2));
                break;

            case '/':
                if (num2 != 0)
                    Console.WriteLine("Division = " + ((double)num1 / num2));
                else
                    Console.WriteLine("Cannot divide by zero");
                break;

            default:
                Console.WriteLine("Invalid Operator!");
                break;
        }

        Console.ReadKey();
    }
}
