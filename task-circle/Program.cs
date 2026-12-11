
using System;

class Program
{
    static void Main()
    {
        int choice;
        double area;

        Console.WriteLine("===== AREA CALCULATOR =====");
        Console.WriteLine("1. Area of Circle");
        Console.WriteLine("2. Area of Rectangle");
        Console.WriteLine("3. Area of Square");
        Console.WriteLine("4. Area of Triangle");

        Console.Write("Enter Your Choice: ");
        choice = Convert.ToInt32(Console.ReadLine());

        switch (choice)
        {
            case 1:
                Console.Write("Enter Radius: ");
                double r = Convert.ToDouble(Console.ReadLine());

                area = Math.PI * r * r;
                Console.WriteLine("Area of Circle = " + area);
                break;

            case 2:
                Console.Write("Enter Length: ");
                double l = Convert.ToDouble(Console.ReadLine());

                Console.Write("Enter Width: ");
                double w = Convert.ToDouble(Console.ReadLine());

                area = l * w;
                Console.WriteLine("Area of Rectangle = " + area);
                break;

            case 3:
                Console.Write("Enter Side: ");
                double s = Convert.ToDouble(Console.ReadLine());

                area = s * s;
                Console.WriteLine("Area of Square = " + area);
                break;

            case 4:
                Console.Write("Enter Base: ");
                double b = Convert.ToDouble(Console.ReadLine());

                Console.Write("Enter Height: ");
                double h = Convert.ToDouble(Console.ReadLine());

                area = 0.5 * b * h;
                Console.WriteLine("Area of Triangle = " + area);
                break;

            default:
                Console.WriteLine("Invalid Choice!");
                break;
        }
    }
}
