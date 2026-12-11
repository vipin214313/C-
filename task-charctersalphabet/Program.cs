using System;

class Program
{
    static void Main()
    {
        string input;

        Console.Write("Enter a character: ");
        input = Console.ReadLine();

        if (input.Length == 1)
        {
            char ch = input[0];

            if ((ch >= 'A' && ch <= 'Z') || (ch >= 'a' && ch <= 'z'))
            {
                Console.WriteLine("It is an Alphabet");
            }
            else if (ch >= '0' && ch <= '9')
            {
                Console.WriteLine("It is a Digit");
            }
            else
            {
                Console.WriteLine("It is a Special Character");
            }
        }
        else
        {
            Console.WriteLine("Please enter only one character.");
        }
    }
}