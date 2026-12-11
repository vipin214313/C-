
using System;

class Program
{
    static void Main()
    {
        int a, b;
        char op;

        Console.Write("Enter first number: ");
        a = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter second number: ");
        b = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter operator (+, -, *, /, %): ");
        op = Convert.ToChar(Console.ReadLine());

        switch (op)
        {
            case '+':
                Console.WriteLine("Addition = " + (a + b));
                break;

            case '-':
                Console.WriteLine("Subtraction = " + (a - b));
                break;

            case '*':
                Console.WriteLine("Multiplication = " + (a * b));
                break;

            case '/':
                if (b != 0)
                    Console.WriteLine("Division = " + (a / b));
                else
                    Console.WriteLine("Cannot divide by zero");
                break;

            case '%':
                if (b != 0)
                    Console.WriteLine("Modulus = " + (a % b));
                else
                    Console.WriteLine("Cannot divide by zero");
                break;

            default:
                Console.WriteLine("Invalid Operator!");
                break;
        }
    }
}
