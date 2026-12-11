using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter size of array: ");
        int n = int.Parse(Console.ReadLine());
        int[] arr = new int[n];
        int positive = 0, negative = 0, zero = 0;

        Console.WriteLine("Enter " + n + " elements:");
        for (int i = 0; i < n; i++)
        {
            arr[i] = int.Parse(Console.ReadLine());
            if (arr[i] > 0)
                positive++;
            else if (arr[i] < 0)
                negative++;
            else
                zero++;
        }

        Console.WriteLine("Positive numbers = " + positive);
        Console.WriteLine("Negative numbers = " + negative);
        Console.WriteLine("Zeros            = " + zero);
    }
}