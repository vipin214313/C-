using System;

class Program
{
    static void Main()
    {
        int[] arr = new int[5];

        Console.WriteLine("Enter 5 elements:");
        for (int i = 0; i < 5; i++)
        {
            Console.Write("Element :  " + (i + 1) + ": ");
            arr[i] = int.Parse(Console.ReadLine());
        }

        Console.WriteLine("\nArray elements are:");
        for (int i = 0; i < arr.Length; i++)
        {
            Console.Write(arr[i] + " ");
        }
        Console.WriteLine();
    }
}
