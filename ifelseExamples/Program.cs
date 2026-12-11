namespace ifelseExamples
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("enter the age");
            int age = Convert.ToInt32(Console.ReadLine());

            if (age >= 18)
            {
                Console.WriteLine("You are eligible for vote");
            }
            else
            {
                Console.WriteLine("you are note eligible for vote");
            }
        }
    }
}
