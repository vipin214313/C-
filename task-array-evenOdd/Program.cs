using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter size of array: ");
        int n = int.Parse(Console.ReadLine());
        int[] arr = new int[n];
        int even = 0, odd = 0;

        Console.WriteLine("Enter " + n + " elements:");
        for (int i = 0; i < n; i++)
        {
            arr[i] = int.Parse(Console.ReadLine());
            if (arr[i] % 2 == 0)
                even++;
            else
                odd++;
        }

        Console.WriteLine("Even numbers = " + even);
        Console.WriteLine("Odd numbers  = " + odd);
    }
}
