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

            if (ch >= 'A' && ch <= 'Z')
            {
                Console.WriteLine("Uppercase Character");
            }
            else if (ch >= 'a' && ch <= 'z')
            {
                Console.WriteLine("Lowercase Character");
            }
            else
            {
                Console.WriteLine("It is not an alphabet");
            }
        }
        else
        {
            Console.WriteLine("Please enter only one character.");
        }
    }
}