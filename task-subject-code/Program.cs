
using System;

class Program
{
    static void Main()
    {
        int code;

        Console.WriteLine("===== SUBJECT MENU =====");
        Console.WriteLine("101. English");
        Console.WriteLine("102. Hindi");
        Console.WriteLine("103. Mathematics");
        Console.WriteLine("104. Science");
        Console.WriteLine("105. Computer");

        Console.Write("Enter Subject Code: ");
        code = Convert.ToInt32(Console.ReadLine());

        switch (code)
        {
            case 101:
                Console.WriteLine("Subject Name: English");
                break;

            case 102:
                Console.WriteLine("Subject Name: Hindi");
                break;

            case 103:
                Console.WriteLine("Subject Name: Mathematics");
                break;

            case 104:
                Console.WriteLine("Subject Name: Science");
                break;

            case 105:
                Console.WriteLine("Subject Name: Computer");
                break;

            default:
                Console.WriteLine("Invalid Subject Code!");
                break;
        }
    }
}
