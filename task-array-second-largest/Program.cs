using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter size of array (minimum 2): ");
        int n = int.Parse(Console.ReadLine());
        int[] arr = new int[n];

        Console.WriteLine("Enter " + n + " elements:");
        for (int i = 0; i < n; i++)
            arr[i] = int.Parse(Console.ReadLine());

        int largest = int.MinValue;
        int second = int.MinValue;

        for (int i = 0; i < n; i++)
        {
            if (arr[i] > largest)
            {
                second = largest;
                largest = arr[i];
            }
            else if (arr[i] > second && arr[i] != largest)
            {
                second = arr[i];
            }
        }

        if (second == int.MinValue)
            Console.WriteLine("Second largest element nahi mila (sab elements same hain).");
        else
            Console.WriteLine("Second largest element = " + second);
    }
}
