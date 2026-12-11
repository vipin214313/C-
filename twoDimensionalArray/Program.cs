namespace twoDimensionalArray
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[,] demo1 = { { 10, 20, 30 }, { 40, 50, 60 } };
            Console.WriteLine(demo1[0, 0]);
            Console.WriteLine(demo1[0, 1]);
            Console.WriteLine(demo1[0, 2]);
            Console.WriteLine(demo1[1, 0]);
            Console.WriteLine(demo1[1, 1]);
            Console.WriteLine(demo1[1, 2]);
        }
    }
}
