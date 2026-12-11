namespace task_even_odd
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num;
            Console.WriteLine("Enter the numbers");

            num = int.Parse(Console.ReadLine());

            if(num%2 == 0)
            {
                Console.WriteLine("even numbers");
            }
            else
            {
                Console.WriteLine("odd numbers");
            }
        }
    }
}
