
using System;

class Program
{
    static void Main()
    {
        int choice;
        double temp, result;

        Console.WriteLine("===== TEMPERATURE CONVERTER =====");
        Console.WriteLine("1. Celsius to Fahrenheit");
        Console.WriteLine("2. Fahrenheit to Celsius");

        Console.Write("Enter Your Choice: ");
        choice = Convert.ToInt32(Console.ReadLine());

        switch (choice)
        {
            case 1:
                Console.Write("Enter Temperature in Celsius: ");
                temp = Convert.ToDouble(Console.ReadLine());

                result = (temp * 9 / 5) + 32;

                Console.WriteLine("Temperature in Fahrenheit = " + result);
                break;

            case 2:
                Console.Write("Enter Temperature in Fahrenheit: ");
                temp = Convert.ToDouble(Console.ReadLine());

                result = (temp - 32) * 5 / 9;

                Console.WriteLine("Temperature in Celsius = " + result);
                break;

            default:
                Console.WriteLine("Invalid Choice!");
                break;
        }
    }
}
