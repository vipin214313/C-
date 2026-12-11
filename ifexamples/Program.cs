namespace ifexamples
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter the age : ");
            int age=Convert.ToInt32(Console.ReadLine());
            if (age >= 18)
            {
                Console.WriteLine("you are eligible for vote");
            }
            Console.ReadKey();
        }
    }
}
