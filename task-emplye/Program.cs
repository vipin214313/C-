using System;

class Program
{
    static void Main()
    {
        double salary, bonus;
        int experience;

        Console.Write("Enter employee salary: ");
        salary = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter years of experience: ");
        experience = Convert.ToInt32(Console.ReadLine());

        if (salary < 0 || experience < 0)
        {
            Console.WriteLine("Invalid Input");
        }
        else if (experience >= 10)
        {
            bonus = salary * 20 / 100;
            Console.WriteLine("Bonus = Rs. " + bonus);
        }
        else if (experience >= 5)
        {
            bonus = salary * 10 / 100;
            Console.WriteLine("Bonus = Rs. " + bonus);
        }
        else if (experience >= 2)
        {
            bonus = salary * 5 / 100;
            Console.WriteLine("Bonus = Rs. " + bonus);
        }
        else
        {
            bonus = 0;
            Console.WriteLine("No Bonus");
        }
    }
}