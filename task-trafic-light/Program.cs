
using System;

class Program
{
    static void Main()
    {
        int choice;

        Console.WriteLine("===== TRAFFIC LIGHT SYSTEM =====");
        Console.WriteLine("1. Red");
        Console.WriteLine("2. Yellow");
        Console.WriteLine("3. Green");

        Console.Write("Enter Your Choice: ");
        choice = Convert.ToInt32(Console.ReadLine());

        switch (choice)
        {
            case 1:
                Console.WriteLine("RED LIGHT - STOP!");
                break;

            case 2:
                Console.WriteLine("YELLOW LIGHT - GET READY!");
                break;

            case 3:
                Console.WriteLine("GREEN LIGHT - GO!");
                break;

            default:
                Console.WriteLine("Invalid Choice!");
                break;
        }
    }
}
