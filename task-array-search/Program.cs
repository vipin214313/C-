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

        Console.Write("Enter element to search: ");
        int key = int.Parse(Console.ReadLine());

        bool found = false;
        for (int i = 0; i < n; i++)
        {
            if (arr[i] == key)
            {
                Console.WriteLine("Element " + key + " found at index " + i + " (position " + (i + 1) + ")");
                found = true;
                break;
            }
        }

        if (!found)
            Console.WriteLine("Element " + key + " not found in the array.");
    }
}
