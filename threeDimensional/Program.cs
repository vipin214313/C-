namespace Threedimesionalarray
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[,,] arrayName = new int[2, 2, 2];
            Console.WriteLine("Enter the 8 Number of element");
            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    for (int k = 0; k < 2; k++)
                    {
                        Console.WriteLine("Enter the value");
                        arrayName[i, j, k] = Convert.ToInt32(Console.ReadLine());
                    }
                }
            }
            Console.WriteLine("\n 3d array print of elements : ");
            for (int i = 0; i < 2; i++)
            {
                Console.WriteLine("Block" + (i + 1));
                for (int j = 0; j < 2; j++)
                {
                    for (int k = 0; k < 2; k++)
                    {
                        Console.Write(arrayName[i, j, k] + " ");
                    }
                    Console.WriteLine();
                    Console.ReadKey();
                }
            }
        }
    }
}