
using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter Month Number (1-12): ");
        int month = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter Year: ");
        int year = Convert.ToInt32(Console.ReadLine());

        switch (month)
        {
            case 1:
            case 3:
            case 5:
            case 7:
            case 8:
            case 10:
            case 12:
                Console.WriteLine("This month has 31 days.");
                break;

            case 4:
            case 6:
            case 9:
            case 11:
                Console.WriteLine("This month has 30 days.");
                break;

            case 2:
                if (DateTime.IsLeapYear(year))
                {
                    Console.WriteLine("February has 29 days.");
                }
                else
                {
                    Console.WriteLine("February has 28 days.");
                }
                break;

            default:
                Console.WriteLine("Invalid Month Number!");
                break;
        }
    }
}
