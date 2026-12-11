namespace task_gretestTwo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num;
            Console.WriteLine("Enter the first numbers");
            num = int.Parse(Console.ReadLine());

            if (num % 5 == 0)
            {
                Console.WriteLine("Numbers is divided by 5");
            }
            else
            {
                Console.WriteLine("not divisiable by 5");
            }
            
        }
    }
}
