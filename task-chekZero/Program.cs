namespace task_chekZero
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num;
            Console.WriteLine("Enter the numbers");
            num = int.Parse(Console.ReadLine());

            if(num == 0)
            {
                Console.WriteLine("zero numbers");
            }
            else
            {
                Console.WriteLine("not zero");
            }
        }
    }
}
