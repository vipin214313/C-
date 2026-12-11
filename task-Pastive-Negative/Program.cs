namespace task_Pastive_Negative
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("enter the numbers");

            int num = int.Parse(Console.ReadLine());


            if (num > 0)
            {
                Console.WriteLine("Number is Positive");
            }
            else if (num < 0)
            {
                Console.WriteLine("Number is Negative");
            }
            else
            {
                Console.WriteLine("Number is Zero");
            }
        }
    }
}
