using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter size of array: ");
        int n = int.Parse(Console.ReadLine());
        int[] arr = new int[n];

        Console.WriteLine("Enter " + n + " elements:");
        for (int i = 0; i < n; i++)
            arr[i] = int.Parse(Console.ReadLine());

        int smallest = arr[0];
        for (int i = 1; i < n; i++)
        {
            if (arr[i] < smallest)
                smallest = arr[i];
        }

        Console.WriteLine("Smallest element = " + smallest);
    }
}
