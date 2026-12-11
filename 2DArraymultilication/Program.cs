namespace _2DArraymultilication
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[,] demo1 = new int[3, 3];
            Console.WriteLine("Enter the Element 9: ");

            for(int i=0; i<3; i++)
            {
                for(int j=0; j < 3; j++)
                {
                    demo1[i, j] = Convert.ToInt32(Console.ReadLine());
                }
            }
            Console.WriteLine("print the matrix : ");

            for(int x = 0; x < 3; x++)
            {
                for(int d = 0; d < 3; d++)
                {
                    Console.Write(demo1[x, d] + "\t");
                }
                Console.WriteLine();
            }
        }
    }
}
